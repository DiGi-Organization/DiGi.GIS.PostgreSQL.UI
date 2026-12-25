using DiGi.Core.Classes;
using DiGi.GIS.PostgreSQL.UI.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.GIS.PostgreSQL.UI.Classes
{
    /// <summary>
    /// The connection file of the "DiGi Node" page: the address of the server and the operator key of its <c>node/admin/</c> routes.
    /// </summary>
    public class NodeAdminClientConfigurationFile : ConfigurationFile, IGISPostgreSQLUIObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminClientConfigurationFile"/> class.
        /// </summary>
        public NodeAdminClientConfigurationFile()
            : base()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminClientConfigurationFile"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAdminClientConfigurationFile(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminClientConfigurationFile"/> class from a read configuration file.
        /// </summary>
        /// <param name="configurationFile">The configuration file.</param>
        public NodeAdminClientConfigurationFile(ConfigurationFile? configurationFile)
            : base(configurationFile)
        {
        }

        /// <summary>
        /// Gets or sets the address of the server.
        /// </summary>
        [JsonIgnore]
        public string? Url
        {
            get
            {
                return GetValue<string>(Constants.Names.NodeAdminClientConfigurationFile.Url);
            }

            set
            {
                Add(Constants.Names.NodeAdminClientConfigurationFile.Url, value);
            }
        }

        /// <summary>
        /// Gets or sets the operator key. It is a secret: it is never logged or shown.
        /// </summary>
        [JsonIgnore]
        public string? Key
        {
            get
            {
                return GetValue<string>(Constants.Names.NodeAdminClientConfigurationFile.Key);
            }

            set
            {
                Add(Constants.Names.NodeAdminClientConfigurationFile.Key, value);
            }
        }
    }
}
