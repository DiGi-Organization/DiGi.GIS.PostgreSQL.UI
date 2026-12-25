using DiGi.Core;
using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Writes a value of the "DiGi Node" page as its text: a time in the local zone, an enum by its description, an account by its address and number.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The text; empty for no value.</returns>
        public static string NodeAdminText(object? value)
        {
            return value switch
            {
                null => string.Empty,
                string text => text,
                DateTimeOffset dateTimeOffset => dateTimeOffset.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
                // Where a setting's value comes from is said as the page names the levels.
                NodeSettingSource.Undefined => "Default",
                NodeSettingSource.Platform => "Everybody",
                Enum @enum => @enum.Description() ?? @enum.ToString(),
                NodeUser nodeUser => string.IsNullOrWhiteSpace(nodeUser.Email) ? $"#{nodeUser.UserId}" : $"{nodeUser.Email} (#{nodeUser.UserId})",
                IEnumerable<NodeUser> nodeUsers => string.Join(", ", nodeUsers.Select(x => NodeAdminText(x))),
                IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                _ => value.ToString() ?? string.Empty
            };
        }

        /// <summary>
        /// Writes a JSON text of the server, such as the evidence of a dispute, over several lines.
        /// </summary>
        /// <param name="json">The JSON text.</param>
        /// <returns>The indented text; the text as it is when it is no JSON; empty for no text.</returns>
        public static string NodeAdminText_Json(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return string.Empty;
            }

            try
            {
                using JsonDocument jsonDocument = JsonDocument.Parse(json);

                using MemoryStream memoryStream = new();
                using (Utf8JsonWriter utf8JsonWriter = new(memoryStream, new JsonWriterOptions() { Indented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
                {
                    jsonDocument.RootElement.WriteTo(utf8JsonWriter);
                }

                return Encoding.UTF8.GetString(memoryStream.ToArray());
            }
            catch (JsonException)
            {
                return json;
            }
        }
    }
}
