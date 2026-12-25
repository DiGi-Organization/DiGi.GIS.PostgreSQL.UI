using DiGi.Core.Interfaces;
using System.Linq;
using System.Text.Json;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the result an operator route answered with.
        /// </summary>
        /// <typeparam name="T">The type of the result.</typeparam>
        /// <param name="json">The body of the answer.</param>
        /// <returns>The result, or null when the body is none, such as the page of a proxy under a success status.</returns>
        public static T? NodeAdminResult<T>(string? json) where T : class, ISerializableObject
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                return Core.Convert.ToDiGi<T>(json)?.FirstOrDefault();
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
