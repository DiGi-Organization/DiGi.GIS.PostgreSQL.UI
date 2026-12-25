using DiGi.Core.Classes;
using DiGi.GIS.PostgreSQL.UI.Classes;
using System;
using System.IO;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Reads the connection file of the "DiGi Node" page.
        /// </summary>
        /// <param name="path">The path of the file, or null for <c>Node_WebAPI_Client.conf</c> beside the application.</param>
        /// <returns>The file, or null when there is none or it cannot be read.</returns>
        public static NodeAdminClientConfigurationFile? NodeAdminClientConfigurationFile(string? path = null)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Constants.FileName.NodeWebAPIClientConfigurationFile);
            }

            if (!System.IO.File.Exists(path))
            {
                return null;
            }

            ConfigurationFile? configurationFile = Core.Create.ConfigurationFile(path);
            if (configurationFile is null)
            {
                return null;
            }

            return new NodeAdminClientConfigurationFile(configurationFile);
        }
    }
}
