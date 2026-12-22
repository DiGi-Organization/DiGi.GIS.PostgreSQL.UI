using DiGi.Geometry.Planar.Classes;
using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.PostgreSQL.Enums;
using DiGi.GIS.PostgreSQL.UI.Interfaces;
using DiGi.GIS.PostgreSQL.UI.Windows;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.PostgreSQL.UI.Classes
{
    /// <summary>
    /// The tray-side wrapper of <see cref="PostgreSQLOpenBuildingPlanningMeasureTask"/> (DiGi-Organization/DiGi.GIS.PostgreSQL#128): it asks the operator which datasets to compute, over which scope, with which grid cell sizes, minimum areas and search distance and whether to store the results, then runs the core task and writes the run report.
    /// <para>The converters the run needs - the open building, planning measure and CityGML building converters on Storage, BDOT10k and the county parts on Main - are checked before the dialog, so a tray without them refuses with a reason instead of opening a window for a run that cannot start. The county list is read on this thread; the window is shown on the dispatcher. The window edits a copy: a cancelled dialog leaves the task's options as they were and ends the run before anything is read or written. <see cref="SkipOptionsDialog"/> is the seam a test or a hosted run uses instead.</para>
    /// <para>What the dialog asked is checked once more through <see cref="Query.OpenBuildingPlanningMeasureOptionsMessage(PostgreSQLOpenBuildingPlanningMeasureTaskOptions?)"/> before the core task starts.</para>
    /// </summary>
    public class UIOpenBuildingPlanningMeasureTask : PostgreSQLOpenBuildingPlanningMeasureTask, IGISPostgreSQLUIObject
    {
        /// <summary>
        /// The report file name; one file, rewritten by every run, beside the application.
        /// </summary>
        private const string ReportFileName = "OpenBuilding_PlanningMeasure_Report.txt";

        /// <summary>
        /// Initializes a new instance of the <see cref="UIOpenBuildingPlanningMeasureTask"/> class.
        /// </summary>
        /// <param name="gISPostgreSQLConverterManager">The manager holding the PostgreSQL converters.</param>
        public UIOpenBuildingPlanningMeasureTask(GISPostgreSQLConverterManager gISPostgreSQLConverterManager)
            : base(gISPostgreSQLConverterManager)
        {
        }

        /// <summary>
        /// Gets or sets whether the options dialog is skipped and the run takes its options from the task's properties as they are.
        /// <para>The dialog needs a running WPF application, which a test host has not got. Off for the row the tray registers.</para>
        /// </summary>
        public bool SkipOptionsDialog { get; set; }

        /// <summary>
        /// Asks for the run's options, validates them, runs the core computation and writes the run report.
        /// </summary>
        /// <param name="progress">A progress reporter carrying the running total of rows computed.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the operation.</param>
        /// <returns>A task representing the asynchronous operation. Returns true when every county group of every dataset was computed; false when the run was refused, cancelled in the dialog or a group failed.</returns>
        protected override async Task<bool> ExecuteAsync(IProgress<long> progress, CancellationToken cancellationToken)
        {
            DateTime started = DateTime.Now;

            if (!SkipOptionsDialog)
            {
                // What the run cannot do without is checked before the dialog (Coding - Background Tasks.md section 2).
                if (gISPostgreSQLConverterManager.GetPostgreSQLConverter<OpenBuildingPostgreSQLConverter>() is null
                    || gISPostgreSQLConverterManager.GetPostgreSQLConverter<OpenBuildingPlanningMeasurePostgreSQLConverter>() is null
                    || gISPostgreSQLConverterManager.GetPostgreSQLConverter<BuildingPostgreSQLConverter>() is null
                    || gISPostgreSQLConverterManager.GetPostgreSQLConverter<Building2DPostgreSQLConverter>() is null)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: a Storage or Main converter is missing - the footprints cannot be read or the measures stored", nameof(UIOpenBuildingPlanningMeasureTask));
                    return false;
                }

                AdministrativeAreal2DPostgreSQLConverter? administrativeAreal2DPostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<AdministrativeAreal2DPostgreSQLConverter>();
                if (administrativeAreal2DPostgreSQLConverter is null)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: no {Converter} - the county parts cannot be listed to scope the run", nameof(UIOpenBuildingPlanningMeasureTask), nameof(AdministrativeAreal2DPostgreSQLConverter));
                    return false;
                }

                if (System.Windows.Application.Current is not System.Windows.Application application)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: no WPF application is running - the planning measure options cannot be asked for", nameof(UIOpenBuildingPlanningMeasureTask));
                    return false;
                }

                // Read on this thread, shown on the user interface thread.
                List<AdministrativeAreal2DReference>? administrativeAreal2DReferences = await administrativeAreal2DPostgreSQLConverter.GetAdministrativeAreal2DReferencesByAdministrativeArealTypeAsync(AdministrativeArealType.County, cancellationToken: cancellationToken);
                if (administrativeAreal2DReferences is null)
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the county parts could not be read - the scope cannot be asked for", nameof(UIOpenBuildingPlanningMeasureTask));
                    return false;
                }

                PostgreSQLOpenBuildingPlanningMeasureTaskOptions? postgreSQLOpenBuildingPlanningMeasureTaskOptions = null;

                application.Dispatcher.Invoke(() =>
                {
                    OpenBuildingPlanningMeasureOptionsWindow openBuildingPlanningMeasureOptionsWindow = new(PostgreSQLOpenBuildingPlanningMeasureTaskOptions, administrativeAreal2DReferences);

                    if (openBuildingPlanningMeasureOptionsWindow.ShowDialog() is not bool dialogResult || !dialogResult)
                    {
                        return;
                    }

                    postgreSQLOpenBuildingPlanningMeasureTaskOptions = openBuildingPlanningMeasureOptionsWindow.PostgreSQLOpenBuildingPlanningMeasureTaskOptions;
                });

                // A cancelled dialog ends the run here rather than starting a computation nobody scoped.
                if (postgreSQLOpenBuildingPlanningMeasureTaskOptions is null)
                {
                    Serilog.Modify.Log("{Type}: the planning measure options were cancelled - nothing was read or written", nameof(UIOpenBuildingPlanningMeasureTask));
                    CancelRun();
                    return false;
                }

                PostgreSQLOpenBuildingPlanningMeasureTaskOptions = postgreSQLOpenBuildingPlanningMeasureTaskOptions;
            }

            if (Query.OpenBuildingPlanningMeasureOptionsMessage(PostgreSQLOpenBuildingPlanningMeasureTaskOptions) is string message)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: {Message} - nothing was computed", nameof(UIOpenBuildingPlanningMeasureTask), message);
                return false;
            }

            bool succeeded;
            try
            {
                succeeded = await base.ExecuteAsync(progress, cancellationToken);
            }
            catch (Exception exception)
            {
                // The report goes out for a run that faulted or was cancelled too: the groups it finished belong
                // on disk while they are known.
                WriteReport(started, false, exception, cancellationToken);
                throw;
            }

            WriteReport(started, succeeded, null, cancellationToken);

            return succeeded;
        }

        /// <summary>
        /// Writes the run report next to this application: the datasets, the scope, the measures asked for, whether they were stored and one line per county part, dataset and minimum area.
        /// <para>Written for a failed and a cancelled run as well, and a failure to write it is logged rather than thrown. The figures describe the database the tray is connected to.</para>
        /// </summary>
        /// <param name="started">When the run started, for the report's duration.</param>
        /// <param name="succeeded">What the core task answered for the run.</param>
        /// <param name="exception">The exception that ended the run, or null when none escaped the core task.</param>
        /// <param name="cancellationToken">The token the run observed, so the report can say whether it was cancelled.</param>
        private void WriteReport(DateTime started, bool succeeded, Exception? exception, CancellationToken cancellationToken)
        {
            static string Format(double? value, string format)
            {
                return value is double value_Temp ? value_Temp.ToString(format, CultureInfo.InvariantCulture) : "-";
            }

            try
            {
                PostgreSQLOpenBuildingPlanningMeasureTaskOptions options = PostgreSQLOpenBuildingPlanningMeasureTaskOptions;

                string datasets = options.DatasetKeys is HashSet<string> datasetKeys ? string.Join(' ', datasetKeys.OrderBy(x => x, StringComparer.Ordinal)) : "BDOT10k and all five footprint datasets";

                string scope;
                if (options.CountyIds is HashSet<int> countyIds && countyIds.Count != 0)
                {
                    scope = string.Create(CultureInfo.InvariantCulture, $"county parts ({countyIds.Count}, widened to their siblings by the run): {string.Join(' ', countyIds.OrderBy(x => x))}");
                }
                else if (options.BoundingBox2D is BoundingBox2D boundingBox2D)
                {
                    scope = string.Create(CultureInfo.InvariantCulture, $"bounding box ({boundingBox2D.Min.X}, {boundingBox2D.Min.Y}) - ({boundingBox2D.Max.X}, {boundingBox2D.Max.Y})");
                }
                else
                {
                    scope = "(none)";
                }

                List<string> lines =
                [
                    "Open building planning measures",
                    $"Datasets: {datasets}",
                    $"Scope: {scope}",
                    string.Create(CultureInfo.InvariantCulture, $"Measures: grid cells {string.Join(' ', (options.CellSizes ?? []).OrderBy(x => x))} m, minimum areas {string.Join(' ', (options.MinAreas ?? []).OrderBy(x => x))} m2, search distance {options.MaxSearchDistance} m"),
                    options.Persist ? "Results: stored (those of every county group in scope were replaced)" : "Results: not stored (the county figures below were computed in memory)",
                    $"Started: {started.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}",
                    $"Finished: {DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)}",
                    string.Create(CultureInfo.InvariantCulture, $"Rows: {RowCount}"),
                    string.Create(CultureInfo.InvariantCulture, $"Failed county groups: {FailedGroupCount}"),
                    "County parts (county part | dataset | minimum area | buildings | built-up area m2 | touching share | median distance m, all | median distance m, not touching | LoD2 buildings | LoD2 roof / footprint):"
                ];

                foreach (OpenBuildingPlanningMeasureResult openBuildingPlanningMeasureResult in CountyOpenBuildingPlanningMeasureResults.OrderBy(x => x.CountyId).ThenBy(x => x.DatasetKey, StringComparer.Ordinal).ThenBy(x => x.MinArea))
                {
                    double? touchingShare = openBuildingPlanningMeasureResult.NearestCount > 0 ? (double)openBuildingPlanningMeasureResult.NearestZeroCount / openBuildingPlanningMeasureResult.NearestCount : null;
                    double? roofRatio = openBuildingPlanningMeasureResult.LoD2FootprintArea > 0 ? openBuildingPlanningMeasureResult.LoD2RoofArea / openBuildingPlanningMeasureResult.LoD2FootprintArea : null;

                    lines.Add(string.Create(
                        CultureInfo.InvariantCulture,
                        $"  {openBuildingPlanningMeasureResult.CountyId} | {openBuildingPlanningMeasureResult.DatasetKey} | {openBuildingPlanningMeasureResult.MinArea} | {openBuildingPlanningMeasureResult.BuildingCount} | {openBuildingPlanningMeasureResult.FootprintArea:0} | {Format(touchingShare, "0.000")} | {Format(openBuildingPlanningMeasureResult.NearestMedian, "0.00")} | {Format(openBuildingPlanningMeasureResult.NearestNonTouchingMedian, "0.00")} | {openBuildingPlanningMeasureResult.LoD2BuildingCount} | {Format(roofRatio, "0.000")}"));
                }

                lines.Add($"Cancelled: {cancellationToken.IsCancellationRequested}");
                lines.Add($"Succeeded: {succeeded}");
                lines.Add($"Exception: {exception?.ToString() ?? "(none)"}");

                string path_Report = Path.Combine(AppContext.BaseDirectory, ReportFileName);
                File.WriteAllLines(path_Report, lines, Encoding.UTF8);

                Serilog.Modify.Log("Open building planning measure report written to {Path}", path_Report);
            }
            catch (Exception exception_Temp)
            {
                Serilog.Modify.Log(exception_Temp, "{Type}: the run report could not be written", nameof(UIOpenBuildingPlanningMeasureTask));
            }
        }
    }
}
