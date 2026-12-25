namespace DiGi.GIS.PostgreSQL.UI.Constants
{
    /// <summary>
    /// The operator routes of DiGi Node, relative to the address of the server (DiGi.Node <c>04 - Node Protocol.md</c>, "Operator routes").
    /// </summary>
    public static class NodeAdminUri
    {
        /// <summary>
        /// Every machine that was not removed.
        /// </summary>
        public const string Nodes = "node/admin/nodes";

        /// <summary>
        /// Jobs and workflows.
        /// </summary>
        public const string Jobs = "node/admin/jobs";

        /// <summary>
        /// The open alarms and those of the last 90 days.
        /// </summary>
        public const string Alarms = "node/admin/alarms";

        /// <summary>
        /// The packages; one package is below it, under its identifier.
        /// </summary>
        public const string Packages = "node/admin/packages";

        /// <summary>
        /// The settings.
        /// </summary>
        public const string Settings = "node/admin/settings";

        /// <summary>
        /// Stop now, everything.
        /// </summary>
        public const string Stop = "node/admin/stop";

        /// <summary>
        /// The end of stop now, everything.
        /// </summary>
        public const string Resume = "node/admin/resume";

        /// <summary>
        /// The accounts; one account is below it, under its identifier.
        /// </summary>
        public const string Accounts = "node/admin/accounts";
    }
}
