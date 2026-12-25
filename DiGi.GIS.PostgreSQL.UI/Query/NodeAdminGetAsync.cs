using DiGi.GIS.PostgreSQL.UI.Classes;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads an operator route.
        /// </summary>
        /// <param name="httpClient">The client of <see cref="Create.HttpClient_NodeAdmin"/>.</param>
        /// <param name="requestUri">The route, relative to the address of the server.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer.</returns>
        public static async Task<NodeAdminResponse> NodeAdminGetAsync(this HttpClient? httpClient, string requestUri, CancellationToken cancellationToken = default)
        {
            using HttpRequestMessage httpRequestMessage = new(HttpMethod.Get, requestUri);

            return await Create.NodeAdminResponseAsync(httpClient, httpRequestMessage, cancellationToken);
        }
    }
}
