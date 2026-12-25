using DiGi.GIS.PostgreSQL.UI.Classes;
using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Create
    {
        /// <summary>
        /// The lines of the Settings list: one per setting the server lists, in its order.
        /// <para>Everything about a setting is what the server says: the page keeps no list of its own, so a setting added on the server is complete here without a new build. An answer that names no levels offers the value for everybody only, and the server still refuses what may not be set.</para>
        /// </summary>
        /// <param name="nodeSettingsResult">The answer of the server.</param>
        /// <returns>The lines, or null for no answer.</returns>
        public static List<NodeAdminSettingRow>? NodeAdminSettingRows(NodeSettingsResult? nodeSettingsResult)
        {
            if (nodeSettingsResult?.NodeSettingResults is not List<NodeSettingResult> nodeSettingResults)
            {
                return null;
            }

            List<NodeAdminSettingRow> result = [];
            foreach (NodeSettingResult nodeSettingResult in nodeSettingResults)
            {
                List<NodeSettingSource>? nodeSettingSources = nodeSettingResult.NodeSettingSources;
                NodeSettingUsage? nodeSettingUsage = nodeSettingsResult.NodeSettingUsages?.FirstOrDefault(x => x.Key == nodeSettingResult.Key);

                result.Add(new NodeAdminSettingRow(
                    nodeSettingResult.Key,
                    nodeSettingResult.Description,
                    nodeSettingResult.Unit,
                    nodeSettingResult.DefaultValue,
                    $"{nodeSettingResult.Minimum} – {nodeSettingResult.Maximum}",
                    nodeSettingResult.PlatformValue,
                    nodeSettingResult.AccountValue,
                    nodeSettingResult.Value,
                    nodeSettingResult.Source,
                    nodeSettingUsage?.Value,
                    nodeSettingSources is null || nodeSettingSources.Contains(NodeSettingSource.Platform),
                    nodeSettingSources?.Contains(NodeSettingSource.Account) == true));
            }

            return result;
        }
    }
}
