using DiGi.Node.Classes;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// The accounts the lists of the page name: owners of machines and packages, and accounts of jobs and workflows.
        /// </summary>
        /// <param name="nodeAdminNodes">The machines.</param>
        /// <param name="nodeAdminJobs">The jobs.</param>
        /// <param name="nodeAdminWorkflows">The workflows.</param>
        /// <param name="nodeAdminPackages">The packages.</param>
        /// <returns>Each account once, by address and then number.</returns>
        public static List<NodeUser> NodeAdminUsers(IEnumerable<NodeAdminNode>? nodeAdminNodes, IEnumerable<NodeAdminJob>? nodeAdminJobs, IEnumerable<NodeAdminWorkflow>? nodeAdminWorkflows, IEnumerable<NodeAdminPackage>? nodeAdminPackages)
        {
            IEnumerable<NodeUser?> nodeUsers = (nodeAdminNodes ?? []).SelectMany(x => x.Owners ?? [])
                .Concat((nodeAdminJobs ?? []).Select(x => (NodeUser?)new NodeUser(x.UserId, x.Email)))
                .Concat((nodeAdminWorkflows ?? []).Select(x => (NodeUser?)new NodeUser(x.UserId, x.Email)))
                .Concat((nodeAdminPackages ?? []).Select(x => x.Owner));

            return [.. nodeUsers.OfType<NodeUser>().GroupBy(x => x.UserId).Select(x => x.FirstOrDefault(y => !string.IsNullOrWhiteSpace(y.Email)) ?? x.First()).OrderBy(x => x.Email).ThenBy(x => x.UserId)];
        }
    }
}
