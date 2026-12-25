namespace DiGi.GIS.PostgreSQL.UI.Constants
{
    /// <summary>
    /// Provides constant key names for configuration file settings within the GIS PostgreSQL UI.
    /// </summary>
    public static class Names
    {
        /// <summary>
        /// Provides constant key names for <see cref="Classes.GISPostgreSQLConverterManagerConfigurationFile"/> settings.
        /// </summary>
        public static class GISPostgreSQLConverterManagerConfigurationFile
        {
            /// <summary>
            /// Gets the configuration key name for the API authorization key.
            /// </summary>
            public const string Key = "Key";
        }

        /// <summary>
        /// Provides constant key names for <see cref="Classes.NodeAdminClientConfigurationFile"/> settings.
        /// </summary>
        public static class NodeAdminClientConfigurationFile
        {
            /// <summary>
            /// Gets the configuration key name for the address of the server.
            /// </summary>
            public const string Url = "Url";

            /// <summary>
            /// Gets the configuration key name for the operator key.
            /// </summary>
            public const string Key = "Key";
        }

        /// <summary>
        /// Provides constant key names for the <see cref="FileName.UserSignInFile"/> settings.
        /// </summary>
        public static class UserSignInFile
        {
            /// <summary>
            /// Gets the configuration key name for the email of the last successful sign-in.
            /// </summary>
            public const string Email = "Email";
        }
    }
}
