using DiGi.GIS.PostgreSQL.UI.Classes;
using System;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Sends one request to an operator route and reads the answer. A request is sent once: an action is never repeated on its own.
        /// </summary>
        /// <param name="httpClient">The client of <see cref="HttpClient_NodeAdmin"/>.</param>
        /// <param name="httpRequestMessage">The request.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer; a server that cannot be reached is an unsuccessful answer with its reason.</returns>
        public static async Task<NodeAdminResponse> NodeAdminResponseAsync(HttpClient? httpClient, HttpRequestMessage httpRequestMessage, CancellationToken cancellationToken = default)
        {
            if (httpClient is null)
            {
                return new NodeAdminResponse(false, null, "The connection to the server is not set up.");
            }

            try
            {
                using HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage, cancellationToken);
                string json = await httpResponseMessage.Content.ReadAsStringAsync(cancellationToken);

                return httpResponseMessage.IsSuccessStatusCode
                    ? new NodeAdminResponse(true, json, null)
                    : new NodeAdminResponse(false, null, Query.NodeAdminMessage(httpResponseMessage.StatusCode, json));
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            // ObjectDisposedException: the window that owned the client was closed while the page was still working.
            catch (Exception exception) when (exception is HttpRequestException || exception is IOException || exception is OperationCanceledException || exception is ObjectDisposedException)
            {
                Serilog.Modify.Log(exception, "{Type}: {RequestUri} got no answer", nameof(NodeAdminResponseAsync), httpRequestMessage.RequestUri?.ToString() ?? string.Empty);

                return new NodeAdminResponse(false, null, $"The server gave no answer ({exception.Message}).");
            }
        }
    }
}
