using DiGi.GIS.WebAPI.Classes;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads at the user Web API whether the signed-in account may write shared data (<c>DiGi.User.WebAPI</c> <c>user/shareddatawriter</c>), so a run can say so before it starts.
        /// <para>Denies by default: a blank token, a client that cannot be built, a refused or unanswered request and a body that does not say true each answer false - the caller must never be told an account may store when that could not be established, which is the rule the route itself answers with. Only a cancellation through <paramref name="cancellationToken"/> is rethrown.</para>
        /// </summary>
        /// <param name="gISWebAPIManager">The manager whose GIS client reaches the host the user Web API shares with it.</param>
        /// <param name="tokenString">The session token of the signed-in account.</param>
        /// <param name="cancellationToken">The <see cref="CancellationToken"/> to observe for cancellation requests.</param>
        /// <returns>A task whose result is true only when the route answered that the account may write shared data.</returns>
        public static async Task<bool> SharedDataWriterAsync(this GISWebAPIManager? gISWebAPIManager, string? tokenString, CancellationToken cancellationToken = default)
        {
            if (gISWebAPIManager is null || string.IsNullOrWhiteSpace(tokenString))
            {
                return false;
            }

            HttpClient? httpClient = gISWebAPIManager.CreateHttpClient(WebAPI.Constants.Name.Client.GIS);
            if (httpClient is null)
            {
                return false;
            }

            using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cancellationTokenSource.CancelAfter(Constants.UserSession.RequestTimeout);

            try
            {
                // On the request, not on the client: the client may be shared, and a default header would outlive this call.
                using HttpRequestMessage httpRequestMessage = new(HttpMethod.Get, Constants.UserSession.SharedDataWriterRoute);
                httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenString);

                using HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage, cancellationTokenSource.Token);
                if (!httpResponseMessage.IsSuccessStatusCode)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "The shared data writer of the signed-in account could not be read: {StatusCode}", (int)httpResponseMessage.StatusCode);
                    return false;
                }

                return SharedDataWriter(await httpResponseMessage.Content.ReadAsStringAsync(cancellationTokenSource.Token));
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                Serilog.Modify.Log(exception, "The shared data writer of the signed-in account could not be read");
                return false;
            }
        }
    }
}
