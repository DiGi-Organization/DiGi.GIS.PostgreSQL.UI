using DiGi.GIS.PostgreSQL.UI.Interfaces;
using System;
using System.Globalization;
using System.Windows.Data;

namespace DiGi.GIS.PostgreSQL.UI.Classes
{
    /// <summary>
    /// Shows a value in a list of the "DiGi Node" page as <see cref="Query.NodeAdminText(object?)"/> writes it.
    /// </summary>
    public class NodeAdminTextConverter : IValueConverter, IGISPostgreSQLUIObject
    {
        /// <inheritdoc/>
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Query.NodeAdminText(value);
        }

        /// <inheritdoc/>
        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
