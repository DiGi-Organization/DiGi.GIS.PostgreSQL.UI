using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.PostgreSQL.UI.Interfaces;
using Microsoft.Win32;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.UI.Classes
{
    /// <summary>
    /// Tray entry of <see cref="PostgreSQLBuilding2DGeometrySourceUpdateTask"/>: asks for the BDOT10k package and runs the backfill (DiGi-Organization/DiGi.GIS.PostgreSQL#165).
    /// </summary>
    public class UIPostgreSQLBuilding2DGeometrySourceUpdateTask : PostgreSQLBuilding2DGeometrySourceUpdateTask, IGISPostgreSQLUIObject
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UIPostgreSQLBuilding2DGeometrySourceUpdateTask"/> class.
        /// </summary>
        /// <param name="gISPostgreSQLConverterManager">The manager supplying the converters of the database written.</param>
        public UIPostgreSQLBuilding2DGeometrySourceUpdateTask(GISPostgreSQLConverterManager? gISPostgreSQLConverterManager)
            : base(gISPostgreSQLConverterManager)
        {
        }

        /// <inheritdoc/>
        protected override async Task<bool> ExecuteAsync(IProgress<long> progress, CancellationToken cancellationToken)
        {
            // The dialog is a window and this runs on a thread pool thread, so it is shown on the user interface thread.
            if (System.Windows.Application.Current is not System.Windows.Application application)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "No WPF application is running - the BDOT10k package cannot be asked for");
                return false;
            }

            string? path = null;

            application.Dispatcher.Invoke(() =>
            {
                OpenFileDialog openFileDialog = new()
                {
                    Filter = "zip files (*.zip)|*.zip|All files (*.*)|*.*",
                    Title = "BDOT10k package the buildings were imported from"
                };

                if (openFileDialog.ShowDialog() is true)
                {
                    path = openFileDialog.FileName;
                }
            });

            if (path is null)
            {
                CancelRun();
                return false;
            }

            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return false;
            }

            PostgreSQLBuilding2DGeometrySourceUpdateOptions.SourcePath = path;

            return await base.ExecuteAsync(progress, cancellationToken);
        }
    }
}
