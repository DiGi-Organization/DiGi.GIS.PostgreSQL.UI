using System.Globalization;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// The number of the account typed or chosen on the "DiGi Node" page: a number, or a text of the list, which ends in <c>(#number)</c> or is <c>#number</c>.
        /// </summary>
        /// <param name="text">The text.</param>
        /// <returns>The number, or null when the text names none.</returns>
        public static int? NodeAdminUserId(string? text)
        {
            string value = text?.Trim() ?? string.Empty;

            int index = value.LastIndexOf('#');
            if (index >= 0)
            {
                value = value[(index + 1)..].TrimEnd(')');
            }

            return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int result) ? result : null;
        }
    }
}
