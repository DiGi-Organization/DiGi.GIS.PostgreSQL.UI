using DiGi.GIS.PostgreSQL.UI.Classes;
using System;
using System.Net.Http;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the client of the operator routes: the address of the connection file and its key in the header <c>key</c>.
        /// <para>The key leaves the machine only over HTTPS; plain HTTP is accepted for this machine itself. Redirects are not followed, so the key never reaches another address.</para>
        /// </summary>
        /// <param name="nodeAdminClientConfigurationFile">The connection file.</param>
        /// <param name="httpMessageHandler">The handler that sends the requests, or null for a handler of its own. The client does not dispose a handler that was passed.</param>
        /// <returns>The client, or null without a file, a key or an address the key may be sent to.</returns>
        public static HttpClient? HttpClient_NodeAdmin(NodeAdminClientConfigurationFile? nodeAdminClientConfigurationFile, HttpMessageHandler? httpMessageHandler = null)
        {
            string? key = nodeAdminClientConfigurationFile?.Key?.Trim();
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }

            string? url = nodeAdminClientConfigurationFile?.Url?.Trim();
            if (string.IsNullOrEmpty(url) || !Uri.TryCreate(url.EndsWith('/') ? url : url + "/", UriKind.Absolute, out Uri? uri))
            {
                return null;
            }

            if (uri.Scheme != Uri.UriSchemeHttps && !(uri.Scheme == Uri.UriSchemeHttp && uri.IsLoopback))
            {
                return null;
            }

            HttpClient result = httpMessageHandler is null ? new HttpClient(new HttpClientHandler() { AllowAutoRedirect = false }) : new HttpClient(httpMessageHandler, false);
            result.BaseAddress = uri;
            result.Timeout = TimeSpan.FromSeconds(30);

            if (!result.DefaultRequestHeaders.TryAddWithoutValidation("key", key))
            {
                result.Dispose();
                return null;
            }

            return result;
        }
    }
}
