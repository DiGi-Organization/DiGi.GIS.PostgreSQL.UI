using DiGi.Core.Interfaces;
using DiGi.GIS.PostgreSQL.UI.Classes;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Sends an action to an operator route.
        /// </summary>
        /// <param name="httpClient">The client of <see cref="Create.HttpClient_NodeAdmin"/>.</param>
        /// <param name="requestUri">The route, relative to the address of the server.</param>
        /// <param name="serializableObject">The body, with the reason of the operator.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer.</returns>
        public static async Task<NodeAdminResponse> NodeAdminPostAsync(this HttpClient? httpClient, string requestUri, ISerializableObject serializableObject, CancellationToken cancellationToken = default)
        {
            using HttpRequestMessage httpRequestMessage = new(HttpMethod.Post, requestUri)
            {
                Content = new StringContent(Core.Convert.ToSystem_String(serializableObject)!, Encoding.UTF8, "application/json")
            };

            return await Create.NodeAdminResponseAsync(httpClient, httpRequestMessage, cancellationToken);
        }
    }
}
