using DiGi.Node.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// The route that lists jobs and workflows.
        /// </summary>
        /// <param name="nodeJobStatus">Only this state, or null for every state.</param>
        /// <param name="nodeId">Only this machine, or null for every machine.</param>
        /// <param name="take">The largest number of jobs, and of workflows.</param>
        /// <returns>The route with its query.</returns>
        public static string NodeAdminRequestUri(NodeJobStatus? nodeJobStatus, Guid? nodeId, int take)
        {
            List<string> parameters = [];
            if (nodeJobStatus is NodeJobStatus nodeJobStatus_Temp)
            {
                parameters.Add($"state={((int)nodeJobStatus_Temp).ToString(CultureInfo.InvariantCulture)}");
            }

            if (nodeId is Guid nodeId_Temp)
            {
                parameters.Add($"nodeId={nodeId_Temp:D}");
            }

            parameters.Add($"take={take.ToString(CultureInfo.InvariantCulture)}");

            return $"{Constants.NodeAdminUri.Jobs}?{string.Join('&', parameters)}";
        }

        /// <summary>
        /// The route that reads the settings.
        /// </summary>
        /// <param name="userId">The account whose values are read too, or null for the values for everybody only.</param>
        /// <returns>The route with its query.</returns>
        public static string NodeAdminRequestUri(int? userId)
        {
            return userId is int userId_Temp
                ? $"{Constants.NodeAdminUri.Settings}?userId={userId_Temp.ToString(CultureInfo.InvariantCulture)}"
                : Constants.NodeAdminUri.Settings;
        }
    }
}
