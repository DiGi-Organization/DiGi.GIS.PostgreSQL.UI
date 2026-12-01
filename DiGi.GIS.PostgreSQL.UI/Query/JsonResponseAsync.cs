using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Sends a GET whose 404 or 204 means "nothing stored there" rather than a failure, which <c>DiGi.WebAPI.Query.GetAsync</c> cannot tell apart: it throws for every unsuccessful answer, the valid 404 included (DiGi.GIS.PostgreSQL.UI#51).
        /// <para>Any other unsuccessful answer is logged at Error with the request and its status, and a transport failure or the timeout elapsing is logged with its exception; both answer a failure, never an empty result. A transport failure, a timeout or a transient status (502, 503, 504, 408, 429) is first retried up to 3 times, waiting 2 s, 4 s and 8 s, because the GET is idempotent and one dropped connection must not fail a multi-hour run. Only a cancellation through <paramref name="cancellationToken"/> is rethrown.</para>
        /// </summary>
        /// <param name="httpClient">The HTTP client the request is sent with. A null client answers a failure.</param>
        /// <param name="requestUri">The request URI, relative to the client's base address. A blank URI answers a failure.</param>
        /// <param name="commandTimeout">The timeout in seconds of the request; 0 or less leaves it unbounded here.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the request.</param>
        /// <returns>A task whose result is (true, body) for a 2xx answer with a body, (true, null) for 404, 204 or an empty body, and (false, null) for any other answer or a transport failure.</returns>
        public static async Task<(bool Succeeded, string? Json)> JsonResponseAsync(this HttpClient? httpClient, string? requestUri, int commandTimeout, CancellationToken cancellationToken = default)
        {
            if (httpClient is null || string.IsNullOrWhiteSpace(requestUri))
            {
                return (false, null);
            }

            const int attemptCount = 4;
            TimeSpan retryDelay = TimeSpan.FromSeconds(2);

            for (int attempt = 1; ; attempt++)
            {
                using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                if (commandTimeout > 0)
                {
                    cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(commandTimeout));
                }

                try
                {
                    using HttpResponseMessage httpResponseMessage = await httpClient.GetAsync(requestUri, cancellationTokenSource.Token);
                    if (httpResponseMessage.StatusCode == HttpStatusCode.NotFound || httpResponseMessage.StatusCode == HttpStatusCode.NoContent)
                    {
                        return (true, null);
                    }

                    if (!httpResponseMessage.IsSuccessStatusCode)
                    {
                        if (attempt < attemptCount && DiGi.WebAPI.Query.IsTransient(httpResponseMessage.StatusCode))
                        {
                            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: attempt {Attempt}/{AttemptCount} answered {StatusCode}; retrying in {Delay}s", nameof(JsonResponseAsync), attempt, attemptCount, (int)httpResponseMessage.StatusCode, retryDelay.TotalSeconds);
                        }
                        else
                        {
                            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: {RequestUri} answered {StatusCode}", nameof(JsonResponseAsync), requestUri, (int)httpResponseMessage.StatusCode);
                            return (false, null);
                        }
                    }
                    else
                    {
                        string json = await httpResponseMessage.Content.ReadAsStringAsync(cancellationTokenSource.Token);
                        return string.IsNullOrWhiteSpace(json) ? (true, null) : (true, json);
                    }
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception exception)
                {
                    // A reset connection, DNS failure or the per-attempt timeout - the same request may well succeed again (the GET is idempotent).
                    bool transient = exception is HttpRequestException || exception is System.IO.IOException || exception is OperationCanceledException;
                    if (!transient || attempt >= attemptCount)
                    {
                        Serilog.Modify.Log(exception, "{Type}: {RequestUri} could not be read", nameof(JsonResponseAsync), requestUri);
                        return (false, null);
                    }

                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: attempt {Attempt}/{AttemptCount} hit a transient failure; retrying in {Delay}s. Reason: {Reason}", nameof(JsonResponseAsync), attempt, attemptCount, retryDelay.TotalSeconds, exception.Message);
                }

                await Task.Delay(retryDelay, cancellationToken);
                retryDelay = TimeSpan.FromTicks(retryDelay.Ticks * 2);
            }
        }
    }
}
