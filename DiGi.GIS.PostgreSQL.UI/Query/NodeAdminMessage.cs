using DiGi.Node.Classes;
using System.Linq;
using System.Net;
using System.Text.Json;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Says for the operator why an operator route refused a request.
        /// </summary>
        /// <param name="httpStatusCode">The status of the answer.</param>
        /// <param name="json">The body of the answer.</param>
        /// <returns>The message; the message of the server is kept, because it names for example the range of a setting.</returns>
        public static string NodeAdminMessage(HttpStatusCode httpStatusCode, string? json)
        {
            int status = (int)httpStatusCode;

            NodeErrorResult? nodeErrorResult = null;
            if (!string.IsNullOrWhiteSpace(json))
            {
                try
                {
                    nodeErrorResult = Core.Convert.ToDiGi<NodeErrorResult>(json)?.FirstOrDefault();
                }
                catch (JsonException)
                {
                    nodeErrorResult = null;
                }
            }

            if (httpStatusCode == HttpStatusCode.Unauthorized)
            {
                return $"The operator key was refused ({status}). Check Key in {Constants.FileName.NodeWebAPIClientConfigurationFile}.";
            }

            if (!string.IsNullOrWhiteSpace(nodeErrorResult?.Message))
            {
                return $"{nodeErrorResult.Message} ({status})";
            }

            if (httpStatusCode == HttpStatusCode.NotFound)
            {
                return $"The server does not have this route ({status}). The node service may not be deployed.";
            }

            return $"The server refused the request ({status}).";
        }
    }
}
