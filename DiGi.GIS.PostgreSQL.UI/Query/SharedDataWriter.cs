using System;
using System.Text.Json;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads whether the signed-in account may write shared data out of the body the <c>user/shareddatawriter</c> route of <c>DiGi.User.WebAPI</c> answered with.
        /// <para>Denies by default, the same rule the route answers with: a missing, blank or unparseable body, an object that carries no such value and a value that is not a boolean each answer false, so a body that cannot be understood is never read as a yes.</para>
        /// </summary>
        /// <param name="json">The response body. This value can be null.</param>
        /// <returns>True when the body says the account may write shared data; otherwise, false.</returns>
        public static bool SharedDataWriter(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            try
            {
                using JsonDocument jsonDocument = JsonDocument.Parse(json!);
                if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
                {
                    return false;
                }

                foreach (JsonProperty jsonProperty in jsonDocument.RootElement.EnumerateObject())
                {
                    if (!string.Equals(jsonProperty.Name, "SharedDataWriter", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    return jsonProperty.Value.ValueKind == JsonValueKind.True;
                }

                return false;
            }
            catch (JsonException)
            {
                return false;
            }
        }
    }
}
