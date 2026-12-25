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
        /// <para>The keys, values and ranges are the server's. Its answer names neither the meaning of a setting nor the levels it may be set at, so both come from the settings list of DiGi.Node; a key this application does not know yet is shown without them and offers no account.</para>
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
                NodeSettingDefinition? nodeSettingDefinition = DiGi.Node.Query.NodeSettingDefinition(nodeSettingResult.Key);
                List<NodeSettingSource>? nodeSettingSources = nodeSettingDefinition?.NodeSettingSources;
                NodeSettingUsage? nodeSettingUsage = nodeSettingsResult.NodeSettingUsages?.FirstOrDefault(x => x.Key == nodeSettingResult.Key);

                result.Add(new NodeAdminSettingRow(
                    nodeSettingResult.Key,
                    DiGi.Node.Query.NodeSettingDescription(nodeSettingResult.Key),
                    nodeSettingDefinition?.Unit,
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
