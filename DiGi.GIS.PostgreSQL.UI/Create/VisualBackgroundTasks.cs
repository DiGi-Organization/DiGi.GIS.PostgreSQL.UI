using DiGi.Core;
using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.PostgreSQL.Enums;
using DiGi.GIS.PostgreSQL.UI.Classes;
using DiGi.GIS.PostgreSQL.UI.Enums;
using DiGi.GIS.WebAPI.Classes;
using DiGi.UI.WPF.Interfaces;
using DiGi.User.PostgreSQL.Classes;
using System.Collections.Generic;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates and returns a sorted list of visual background tasks based on the specified operation mode and available managers.
        /// </summary>
        /// <param name="gISPostgreSQLConverterManager">The manager responsible for PostgreSQL conversion operations.</param>
        /// <param name="userPostgreSQLConverterManager">The manager holding the converter for the user database, or null where no User_PostgreSQL_Main.conf names one. Users live in their own database rather than in the one the rest of this application works against.</param>
        /// <param name="gISWebAPIManager">The manager responsible for interacting with the PostgreSQL Web API.</param>
        /// <param name="mode">The operation mode (Server, Client, or both) that determines which tasks are instantiated.</param>
        /// <param name="yearBuiltPredictionConsoleAppPath">An explicit path to the headless Year Built prediction runner, or null to let <see cref="Query.YearBuiltPredictionConsoleAppPath"/> probe for it. A test supplies one to decide whether that task is offered without deploying the runner, the same seam its resolver already carries.</param>
        /// <returns>A list of <see cref="IVisualBackgroundTask"/> objects sorted by name, or null if not applicable.</returns>
        public static List<IVisualBackgroundTask>? VisualBackgroundTasks(GISPostgreSQLConverterManager? gISPostgreSQLConverterManager, UserPostgreSQLConverterManager? userPostgreSQLConverterManager, GISWebAPIManager? gISWebAPIManager, Mode mode, string? yearBuiltPredictionConsoleAppPath = null)
        {
            List<IVisualBackgroundTask> result = [];

            // A task keeps the exception that stopped it in a property and logs nothing, so a failed run left
            // no record of why - the reason existed only as a tooltip on the row. Reporting it here, on the
            // event the base class already raises, covers every task built below and keeps the logging in this
            // project: DiGi.UI.WPF has no logging dependency and does not need one to get this.
            IVisualBackgroundTask Visual(Core.Interfaces.IBackgroundTask backgroundTask, string name, string description)
            {
                backgroundTask.Stopped += (sender, args) =>
                {
                    if (backgroundTask.Exception is System.Exception exception)
                    {
                        Serilog.Modify.Log(exception, "{Name} failed", name);
                    }
                };

                return DiGi.UI.WPF.Create.VisualBackgroundTask(backgroundTask, name, description);
            }

            if (mode == Mode.Server || mode == Mode.ServerAndClient)
            {
                if (gISPostgreSQLConverterManager is not null)
                {
                    result.Add(Visual(new PostgreSQLAdministrativeAreal2DCreateDatabaseTask(gISPostgreSQLConverterManager), "Create main database", "Creates main database for AdministrativeAreal2D and Biulding2D objects"));
                    result.Add(Visual(new PostgreSQLOrtoDatasCreateDatabaseTask(gISPostgreSQLConverterManager), "Create storage database", "Creates storage database for OrtoDatas objects"));
                    if (gISWebAPIManager is not null)
                    {
                        result.Add(Visual(new OrtoDatasTask(gISWebAPIManager, gISPostgreSQLConverterManager), "Bypass upload OrtoDatas from database", "Upload OrtoDatas from database. Direct update of OrtoDatas by bypassing the GIS WebAPI HTTP post."));
                    }

                    // Scoped from a dialog rather than from defaults written here: the cost of this run is the
                    // square of the grid size over the area chosen, from an afternoon over one county to
                    // hundreds of millions of requests over the country, so it is asked for at the moment the
                    // task is started.
                    result.Add(Visual(new UIPostgreSQLTerrainPointUpdateTask(gISWebAPIManager, gISPostgreSQLConverterManager), "Update TerrainPoints", "Updates the TerrainPoints by sampling terrain elevations onto a shared grid, adding points to counties that already have some (e.g. at a finer grid size). It also creates the TerrainPoint table when it does not exist yet. Grid size, override existing and the counties are asked for when the task is started"));
                    result.Add(Visual(new UIPostgreSQLTerrainPointFillGapsTask(gISWebAPIManager, gISPostgreSQLConverterManager), "Fill TerrainPoint gaps", "Measures each county against the lattice and samples only the nodes it is short of, recovering the points a sampling run lost. Grid size and the counties are asked for when the task is started"));

                    // DiGi.GIS#18: the sheet index first, then the backfill that dates every stored image by the sheet
                    // it shows. The import reads the national index in about 23 minutes and only adds rows when GUGiK
                    // publishes a new year; the backfill writes orto_data_acquisition for the county parts it is given
                    // (orto_datas is only read, DiGi.GIS.PostgreSQL#123), and it has no unscoped default.
                    result.Add(Visual(new UIPostgreSQLOrtoSheetUpdateTask(gISWebAPIManager, gISPostgreSQLConverterManager), "Import orthophoto sheet index", "Imports the GUGiK orthophoto sheet index (SkorowidzOrtofomapy<year>) into orto_sheet, one index year at a time, and creates the table when it does not exist yet. The years and the pacing are asked for when the task is started"));
                    result.Add(Visual(new UIPostgreSQLOrtoDatasAcquisitionUpdateTask(gISPostgreSQLConverterManager), "Backfill OrtoDatas acquisition dates", "Dates every stored OrtoDatas image by the orto_sheet sheet it shows (acquisition date, sheet id, content hash) into orto_data_acquisition, one row per image, writing only rows that changed; orto_datas is only read. Import the sheet index first. The county parts, the last fetched year and the paging are asked for when the task is started"));

                    result.Add(Visual(new UIPostgreSQLBuildingDataUpdateTask(gISPostgreSQLConverterManager), "Update building data", "Updates building data from Building2D and the other stored sources. The counties, the kinds of column to write and the statement timeout are asked for when the task is started - unscoped it walks every subdivision in the country"));

                    // Reads the stored building models and writes the building data table directly from the storage
                    // database, so it sits on the server side beside the task it completes: that one fills the
                    // columns the models do not carry, and this one the columns they do.
                    result.Add(Visual(new UIPostgreSQLBuildingDataExternalComponentsUpdateTask(gISPostgreSQLConverterManager), "Update external components area", "Populates the External Components Area columns of building_data (external wall / roof / floor areas by direction and roof tilt), the party wall columns when party walls are selected, and the calculated height from BuildingModels stored in building_model_component"));

                    // Solar urban-context effect (DiGi.GIS.PostgreSQL#107, #136): the solve stores one result per
                    // building and radius, then the summary and the export read what it stored. All three are scoped
                    // from a dialog - unscoped, the solve is the whole country once per radius.
                    result.Add(Visual(new UIPostgreSQLBuildingSolarRadiationSolveTask(gISPostgreSQLConverterManager), "Solve building solar radiation", "Solves the annual solar radiation of every building in the chosen county parts for each neighbour radius (0 = the isolated building) and stores it. The counties, radii, ceilings, tile and batch size are asked for when the task is started. Needs stored building models and EPW files"));
                    result.Add(Visual(new UIPostgreSQLBuildingDataSolarRadiationUpdateTask(gISPostgreSQLConverterManager), "Update building data solar summary", "Writes the yearly solar radiation summary columns of building_data from the stored solar radiation. The counties and the radius (empty = the latest result of any radius) are asked for when the task is started. Solve building solar radiation first"));
                    result.Add(Visual(new UIPostgreSQLBuildingSolarRadiationContextExportTask(gISPostgreSQLConverterManager), "Export solar urban-context table", "Writes one CSV per county part with the irradiation per radius and its shortfall against the isolated building. The counties, radii and output folder are asked for when the task is started. Solve building solar radiation first"));

                    // Monthly heat demand (DiGi.GIS.PostgreSQL#143, DiGi.GIS.PostgreSQL.UI#49): reads the stored solar
                    // results when there are any, so it sits after the solar tasks; scoped from a dialog - unscoped,
                    // it is every building in the country.
                    result.Add(Visual(new UIPostgreSQLBuildingHeatDemandSolveTask(gISPostgreSQLConverterManager), "Solve building heat demand", "Calculates the monthly heat demand of every building in the chosen county parts and stores it in building_heat_demand, with its summary in building_data. The counties, the constructions (typical as built or regulation), the solar radius, the skip of buildings already calculated, the batch size, the ceiling per part, the parallelism and the timeout are asked for when the task is started. Needs stored building models, EPW files and the year built; a building without a stored solar result is calculated unshaded"));

                    Building2DPostgreSQLConverter? building2DPostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<Building2DPostgreSQLConverter>();
                    if (building2DPostgreSQLConverter is not null)
                    {
                        result.Add(Visual(new UIPostgreSQLBuilding2DRefreshTask(building2DPostgreSQLConverter, gISPostgreSQLConverterManager.GetPostgreSQLConverter<AdministrativeAreal2DPostgreSQLConverter>()), "Refresh Building2Ds", "Re-derives each building's subdivision_id from its outline - the smallest subdivision containing it. Batch size, override existing, nested-layer-only and the counties are asked for when the task is started; unscoped and overriding it walks every building in the country"));
                        // DiGi.GIS.PostgreSQL#165: fills geometry_source of the rows already stored, without new identifiers. Asks for the package when started.
                        result.Add(Visual(new UIPostgreSQLBuilding2DGeometrySourceUpdateTask(gISPostgreSQLConverterManager), "Backfill building geometry sources", "Reads the BDOT10k package the buildings were imported from and writes only the geometry source of the stored rows. Counties with no building left without one are skipped"));
                        result.Add(Visual(new PostgreSQLBuilding2DCreateTableTask(building2DPostgreSQLConverter), "Create Building2D table", "Creates or updates (table indexes etc.) Building2D table in database"));
                        OrtoAreaPostgreSQLConverter? ortoAreaPostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<OrtoAreaPostgreSQLConverter>();
                        if (ortoAreaPostgreSQLConverter is not null)
                        {
                            OrtoAreaObjectPostgreSQLConverter? ortoAreaObjectPostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<OrtoAreaObjectPostgreSQLConverter>();
                            OrtoAreaLabelPostgreSQLConverter? ortoAreaLabelPostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<OrtoAreaLabelPostgreSQLConverter>();
                            OrtoAreaImagePostgreSQLConverter? ortoAreaImagePostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<OrtoAreaImagePostgreSQLConverter>();
                            if (ortoAreaObjectPostgreSQLConverter is not null && ortoAreaLabelPostgreSQLConverter is not null && ortoAreaImagePostgreSQLConverter is not null)
                            {
                                result.Add(Visual(new PostgreSQLCreateOrtoAreaTablesTask(ortoAreaPostgreSQLConverter, ortoAreaObjectPostgreSQLConverter, ortoAreaLabelPostgreSQLConverter, ortoAreaImagePostgreSQLConverter), "Create OrtoArea tables", "Creates (or updates indexes on) the full-interpretation test-area tables: orto_area, orto_area_object and orto_area_label on the main database and orto_area_image on the storage database. Idempotent."));
                                result.Add(Visual(new PostgreSQLCollectOrtoAreaTableEvidenceTask(ortoAreaPostgreSQLConverter, ortoAreaImagePostgreSQLConverter), "Collect OrtoArea table evidence", "Read-only: writes a report proving the four test-area tables exist (pg_indexes and information_schema), verifies the NULLS NOT DISTINCT label index from pg_indexes, and runs a self-cleaning insert/read/delete round trip per database. No schema changes."));
                            }
                        }
                    }

                    AdministrativeAreal2DPostgreSQLConverter? administrativeAreal2DPostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<AdministrativeAreal2DPostgreSQLConverter>();
                    if (administrativeAreal2DPostgreSQLConverter is not null)
                    {
                        result.Add(Visual(new PostgreSQLAdministrativeAreal2DRefreshTask(administrativeAreal2DPostgreSQLConverter), "Refresh AdministrativeAreal2Ds", "Refreshes AdministrativeAreal2D table in database"));
                        result.Add(Visual(new PostgreSQLAdministrativeAreal2DCreateTableTask(administrativeAreal2DPostgreSQLConverter), "Create AdministrativeAreal2D table", "Creates or updates (table indexes etc.) AdministrativeAreal2D table in database"));
                    }

                    UnitPostgreSQLConverter? unitPostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<UnitPostgreSQLConverter>();
                    if (unitPostgreSQLConverter is not null)
                    {
                        result.Add(Visual(new PostgreSQLUnitPopulateTask(unitPostgreSQLConverter), "Populate Units from BDL API", "Downloads territorial Units from Central Statistical Office (BDL) API and populates the Unit table in database"));
                        result.Add(Visual(new UIPostgreSQLUnitInsertFromFileTask(unitPostgreSQLConverter), "Populate Units from JSON file", "Populates territorial Units from a JSON file into the Unit table in database"));
                        result.Add(Visual(new PostgreSQLUnitCreateTableTask(unitPostgreSQLConverter), "Create Unit table", "Creates or updates Unit table in database"));
                    }

                    StatisticalDataCollectionPostgreSQLConverter? statisticalDataCollectionPostgreSQLConverter = gISPostgreSQLConverterManager.GetPostgreSQLConverter<StatisticalDataCollectionPostgreSQLConverter>();
                    if (statisticalDataCollectionPostgreSQLConverter is not null)
                    {
                        result.Add(Visual(new UIPostgreSQLStatisticalDataCollectionPopulateTask(statisticalDataCollectionPostgreSQLConverter), "Populate StatisticalDataCollections from directory", "Populates statistical data collections from .sdcf files in a directory into PostgreSQL database"));
                        result.Add(Visual(new UIPostgreSQLStatisticalDataCollectionCreateTableTask(statisticalDataCollectionPostgreSQLConverter), "Create & Populate StatisticalDataCollection table", "Creates StatisticalDataCollection table in database and populates it from .sdcf files in a directory asked for when the task is started"));
                        result.Add(Visual(new PostgreSQLStatisticalDataCollectionCreateTableTask(statisticalDataCollectionPostgreSQLConverter), "Create StatisticalDataCollection table", "Creates or updates StatisticalDataCollection table in database"));
                    }

                    result.Add(Visual(new PostgreSQLOrtoDatasRefreshTask(gISPostgreSQLConverterManager)
                    {
                        PostgreSQLOrtoDatasRefreshOptions = new PostgreSQLOrtoDatasRefreshOptions()
                        {
                            OverrideExisting = false,
                            UpdateSubdivisionIds = true
                        }
                    },
                    "Refresh OrtoDatas", "Queues the orthophoto downloads each county is short of, for the download task to work through. Stores no orthophoto data itself"));

                    result.Add(Visual(new UIPostgreSQLUpdateOccupancyTask(gISPostgreSQLConverterManager), "Update occupancy from database", "Updates occupancy for AdministrativeAreal2Ds (the roll-up, nationwide) and Building2Ds (each subdivision's figure distributed over its buildings). The sides, the clear and the counties for the building side are asked for when the task is started"));

                    // Open building datasets (DiGi-Organization/DiGi.GIS.PostgreSQL#121): one row per dataset,
                    // each fixing the dataset key so a row named for one release cannot import another. What the
                    // rows share is asked when the task starts - the source files, the scope (county parts or an
                    // EPSG:2180 box) and the release metadata - and the SHA-256 is computed from the source
                    // files rather than typed. Every run replaces the previous snapshot in its scope.
                    result.Add(Visual(new UIOpenBuildingImportTask(gISPostgreSQLConverterManager) { DatasetKey = "eubucco" }, "Import EUBUCCO buildings", "Imports EUBUCCO building footprints from a GeoPackage (EPSG:3035) into eubucco_building_2d. Replaces the previous snapshot in scope. The source files, the scope (county parts or a bounding box) and the release metadata are asked for when the task is started; the SHA-256 is computed from the source files"));
                    result.Add(Visual(new UIOpenBuildingImportTask(gISPostgreSQLConverterManager) { DatasetKey = "overture" }, "Import Overture buildings", "Imports Overture Buildings from a GeoParquet bounding-box extract (EPSG:4326) into overture_building_2d. Replaces the previous snapshot in scope. The source files, the scope (county parts or a bounding box) and the release metadata are asked for when the task is started; the SHA-256 is computed from the source files"));
                    result.Add(Visual(new UIOpenBuildingImportTask(gISPostgreSQLConverterManager) { DatasetKey = "osm" }, "Import OSM buildings", "Imports OpenStreetMap building footprints from a dated Geofabrik PBF (EPSG:4326) into osm_building_2d. Replaces the previous snapshot in scope. The source files, the scope (county parts or a bounding box) and the release metadata are asked for when the task is started; the SHA-256 is computed from the source files"));
                    result.Add(Visual(new UIOpenBuildingImportTask(gISPostgreSQLConverterManager) { DatasetKey = "dbsm" }, "Import DBSM buildings", "Imports DBSM building footprints from a GeoPackage into dbsm_building_2d. Replaces the previous snapshot in scope. The source files, the scope (county parts or a bounding box) and the release metadata are asked for when the task is started; the SHA-256 is computed from the source files"));
                    result.Add(Visual(new UIOpenBuildingImportTask(gISPostgreSQLConverterManager) { DatasetKey = "microsoft" }, "Import Microsoft buildings", "Imports Microsoft Global ML building footprints from a GeoJSON sequence (EPSG:4326) into microsoft_building_2d. Replaces the previous snapshot in scope. The source files, the scope (county parts or a bounding box), the release metadata and, for a file outside a quadkey=<digits> folder, its quadkey are asked for when the task is started; the SHA-256 is computed from the source files"));
                    result.Add(Visual(new UIOpenBuildingImportTask(gISPostgreSQLConverterManager) { DatasetKey = "ghs_obat" }, "Import GHS-OBAT attributes", "Imports GHS-OBAT attributes and centroids from its GeoPackage into ghs_obat_building - the GeoPackage alone, since the release's CSV holds the same rows. Replaces the previous snapshot in scope. The source files, the scope (county parts or a bounding box) and the release metadata are asked for when the task is started; the SHA-256 is computed from the source files"));

                    // Matching the open building footprints to BDOT10k (DiGi-Organization/DiGi.GIS.PostgreSQL#127,
                    // DiGi-Organization/DiGi.GIS.PostgreSQL.UI#57): one row for all five footprint datasets. The datasets,
                    // the scope, the rule parameters and whether the links replace the stored snapshot are asked when
                    // the task starts; it reads BDOT10k on Main and the footprints on Storage.
                    result.Add(Visual(new UIOpenBuildingMatchTask(gISPostgreSQLConverterManager), "Match open buildings to BDOT10k", "Matches the open building footprints (EUBUCCO, Overture, OSM, DBSM, Microsoft) to BDOT10k and replaces the links in building_dataset_match for the county groups in scope. The datasets, the scope (county parts or a bounding box), the rule parameters and whether to store the links are asked for when the task is started. Import the datasets first"));

                    // The planning measures of BDOT10k and the open datasets (DiGi-Organization/DiGi.GIS.PostgreSQL#128):
                    // computed once and stored on Storage, because a nearest-building search over a county is too heavy
                    // to run per request. It reads the one-to-one links of the matching above for the LoD2 roof areas.
                    result.Add(Visual(new UIOpenBuildingPlanningMeasureTask(gISPostgreSQLConverterManager), "Compute open building planning measures", "Computes built-up area, distance to the nearest building and roof area of BDOT10k and the open building datasets per county part, municipality and grid cell into building_dataset_planning_measure. The datasets, the scope (county parts or a bounding box), the grid cell sizes, the minimum areas, the search distance and whether to store the results are asked for when the task is started. Match the datasets to BDOT10k first"));

                    // A permanent repair path, in contrast to the temporary county part repair of issue
                    // DiGi-Organization/DiGi.GIS.PostgreSQL#68, which was deleted once the mismatches it chased
                    // were gone: the unique_id-keyed tables stay keyed on (county_id, reference), so a row
                    // filed under the wrong part reads back missing until it is moved. Reports by default.
                    // The scope and the two labels are derived from the options rather than written beside
                    // them, so a row that moves rows between partitions cannot end up labelled as a report.
                    PostgreSQLBuilding2DReferencedObjectsCountyPartRefreshTask postgreSQLBuilding2DReferencedObjectsCountyPartRefreshTask = new(gISPostgreSQLConverterManager)
                    {
                        PostgreSQLBuilding2DReferencedObjectsCountyPartRefreshOptions = new PostgreSQLBuilding2DReferencedObjectsCountyPartRefreshOptions()
                        {
                            DryRun = true
                        }
                    };

                    result.Add(Visual(postgreSQLBuilding2DReferencedObjectsCountyPartRefreshTask,
                    postgreSQLBuilding2DReferencedObjectsCountyPartRefreshTask.PostgreSQLBuilding2DReferencedObjectsCountyPartRefreshOptions.DryRun ? "Report Building2D referenced objects filed under a wrong county part (dry run, writes nothing)" : "Move Building2D referenced objects onto the county part their building sits on (MOVES rows between partitions)",
                    $"Carries the rows of the unique_id-keyed tables - building_model, year_built_data and occupancy_data_building_2d - onto the county part their building sits on. Scope: {(postgreSQLBuilding2DReferencedObjectsCountyPartRefreshTask.PostgreSQLBuilding2DReferencedObjectsCountyPartRefreshOptions.Codes is null ? "every multi-part county code" : $"codes {string.Join(' ', postgreSQLBuilding2DReferencedObjectsCountyPartRefreshTask.PostgreSQLBuilding2DReferencedObjectsCountyPartRefreshOptions.Codes)}")}. {(postgreSQLBuilding2DReferencedObjectsCountyPartRefreshTask.PostgreSQLBuilding2DReferencedObjectsCountyPartRefreshOptions.DryRun ? "Dry run - nothing is written until DryRun is turned off" : "DryRun is OFF - this moves rows between partitions")}"));

                    // Orphan cleanup only. The superseded half went with the unique_id migration of issue
                    // DiGi-Organization/DiGi.GIS.PostgreSQL#5: rows are keyed on the model they hold, so nothing is
                    // keyed on its reference any more and nothing supersedes anything.
                    // What remains answers a different question - whether the building moved. A model whose part no
                    // longer holds its building_2d is what a county part repair run can leave behind,
                    // and it loses its only row when deleted, which is why this stays behind DryRun.
                    // The name and the description are derived from DryRun rather than written beside it, so a row
                    // whose button deletes rows with no undo cannot end up labelled as though it were reporting.
                    PostgreSQLBuildingModelCleanupTask postgreSQLBuildingModelCleanupTask = new(gISPostgreSQLConverterManager)
                    {
                        DryRun = true
                    };

                    result.Add(Visual(postgreSQLBuildingModelCleanupTask,
                    postgreSQLBuildingModelCleanupTask.DryRun ? "Report BuildingModels without a building (dry run, deletes nothing)" : "Remove BuildingModels without a building (DELETES rows)",
                    $"Reports BuildingModel rows whose building no longer exists under the county part holding them. Scope: {(postgreSQLBuildingModelCleanupTask.VoivodeshipCodes is null ? "every voivodeship" : $"voivodeship {string.Join(' ', postgreSQLBuildingModelCleanupTask.VoivodeshipCodes)}")}. {(postgreSQLBuildingModelCleanupTask.DryRun ? "Dry run - nothing is written until DryRun is turned off" : "DryRun is OFF - this writes and has no undo")}"));

                    // Stamps the WGS 84 coordinates and the UTC offset the stored models carry no trace of:
                    // the rows the national regeneration wrote before DiGi.GIS.WebAPI.UI#56 started stamping
                    // the creation paths. Idempotent - a second run reports 0 updated - and checkpointed part
                    // by part, so a run interrupted mid-country resumes rather than restarting. It writes one
                    // JSON key of the row, never the whole model, and never inserts, so it can run beside a
                    // regeneration. Reports by default, and the name and the description are derived from
                    // DryRun rather than written beside it, so a row that stamps rows cannot end up labelled
                    // as a report. The national production run - disk headroom first, then voivodeship by
                    // voivodeship - is tracked in the follow-up issue.
                    UIPostgreSQLBuildingModelBuildingInformationUpdateTask uiPostgreSQLBuildingModelBuildingInformationUpdateTask = new(gISPostgreSQLConverterManager)
                    {
                        DryRun = true
                    };

                    result.Add(Visual(uiPostgreSQLBuildingModelBuildingInformationUpdateTask,
                    uiPostgreSQLBuildingModelBuildingInformationUpdateTask.DryRun ? "Report BuildingModels missing BuildingInformation (dry run, writes nothing)" : "Stamp BuildingInformation on stored BuildingModels (WRITES rows)",
                    $"Stamps the WGS 84 coordinates and the Polish standard-time UTC onto the BuildingInformation of the stored BuildingModels. Scope: {(uiPostgreSQLBuildingModelBuildingInformationUpdateTask.VoivodeshipCodes is null ? "every voivodeship" : $"voivodeship {string.Join(' ', uiPostgreSQLBuildingModelBuildingInformationUpdateTask.VoivodeshipCodes)}")}. {(uiPostgreSQLBuildingModelBuildingInformationUpdateTask.DryRun ? "Dry run - nothing is written until DryRun is turned off" : "DryRun is OFF - this writes")}. The counties, the detail level, the page size, the timeout and the resume behaviour are asked for when the task starts"));
                }

                // Offered only where the conf naming the user database is present. Without it the only
                // outcome a run can have is "no connection", which is not worth a row - the same reason the
                // Year Built task is withheld on a host its runner was never deployed to.
                UserPostgreSQLConverter? userPostgreSQLConverter = userPostgreSQLConverterManager?.GetPostgreSQLConverter<UserPostgreSQLConverter>();
                if (userPostgreSQLConverter is not null && userPostgreSQLConverter.ConnectionData is not null)
                {
                    result.Add(Visual(new UIPostgreSQLUserCreateTask(userPostgreSQLConverter), "Create user", "Creates a user in the user database and stores its password as a PBKDF2 derived key with its salt and iteration count. The email, the optional name, the password and the user level are asked for when the task is started"));
                    result.Add(Visual(new UIPostgreSQLUserSetPasswordTask(userPostgreSQLConverter), "Set a new password", "Replaces the password of an existing account in the user database. The account, the new password and whether its access tokens end are asked for when the task is started; the password rules are the ones the API applies, and setting a password ends every session of that account, which the running hosts refuse within 60 s"));
                    result.Add(Visual(new UIPostgreSQLUserSharedDataWriterTask(userPostgreSQLConverter), "May write shared data", "Sets for every account whether it may write shared data to the shared table. The accounts with their present setting are shown when the task is started; nothing changes until OK. An account left off still computes and still sees its results - they are kept as a private workflow output for 90 days instead of being stored"));
                    result.Add(Visual(new UIPostgreSQLUserAssistantAccessTask(userPostgreSQLConverter), "Set assistant access", "Sets for every account whether the DiGi assistants answer it: Off, only with models the user connected, or also with the models the operator pays for. The accounts with their present setting are shown when the task is started; nothing changes until OK"));
                    result.Add(Visual(new UIPostgreSQLUserAssistantLimitsTask(userPostgreSQLConverter), "Set assistant limits", "Sets the limits of the assistants for everybody or for one account: messages per hour and per day, tokens per day, own messages per day and own models per account. The values with their defaults and ranges are shown when the task is started; a value outside its range is refused, every change needs a reason, and nothing changes until OK"));
                }
            }

            if (mode == Mode.Client || mode == Mode.ServerAndClient)
            {
                // Reads BDL and writes a local file - no Web API or database needed (DiGi-Organization/DiGi.GIS.PostgreSQL#149).
                result.Add(Visual(new UIStatisticalDataCollectionsWriteTask(), "Write StatisticalDataCollections from BDL API", "Writes the BDL statistical data of every unit of a statistical unit file (*.suf) to a statistical data collection file (*.sdcf), fetching only the variables the file lacks, one variable per unit level at once. Asks for both files; the BDL client id is read from BDL.conf (ClientId) beside the application. Load the result with 'Populate StatisticalDataCollections from directory'."));

                if (gISWebAPIManager is not null)
                {
                    result.Add(Visual(new UIUpdateFromFilePostTask(gISWebAPIManager), "Upload Areal2Ds from BDOT10k file", "Upload AdministrativeAreal2Ds and/or Building2Ds from BDOT10k *.zip file"));

                    result.Add(Visual(new UIAdministrativeAreal2DFromFilePostTask(gISWebAPIManager), "Upload AdministrativeAreal2Ds from file", "Uploads AdministrativeAreal2Ds from file to the server"));
                    result.Add(Visual(new UIEPWFileFromFilePostTask(gISWebAPIManager), "Upload EPWFile from file", "Uploads EPWFile from selected file or directory to the server"));
                    result.Add(Visual(new UIBuilding2DsFromFilePostTask(gISWebAPIManager), "Upload Building2Ds from file", "Uploads Building2Ds from file to the server"));
                    result.Add(Visual(new UIAddressPointsFromFilePostTask(gISWebAPIManager), "Upload AddressPoints from file", "Uploads PRG AddressPoints from selected GML file or directory to the server"));
                    result.Add(Visual(new OrtoDatasFromDatabasePostTask(gISWebAPIManager), "Upload OrtoDatas from database", "Uploads OrtoDatas from Building2D information stored in the database to the server"));
                    result.Add(Visual(new UIYearBuiltDatasFromFilePostTask(gISWebAPIManager), "Upload YearBuiltDatas from file", "Uploads YearBuiltDatas from file to the server"));
                    result.Add(Visual(new UIOccupancyDatasFromFilePostTask(gISWebAPIManager), "Upload OccupancyDatas from file", "Uploads OccupancyDatas (Building2D and AdministrativeAreal2D) from file to the server"));

                    result.Add(Visual(new UIBuildingsFromDirectoryPostTask(gISWebAPIManager), "Create CityGML Buildings from directory", "Creates Buildings for Building2Ds from database based on CityGML files saved in directory"));
                    result.Add(Visual(new UIBuildingModelsFromDirectoryPostTask(gISWebAPIManager), "Create BuildingModels from directory", "Creates BuildingModels for Building2Ds from database based on CityGML files saved in directory"));
                    // The national regeneration (issue #2), unscoped: all 406 county parts, ~15.2 million buildings,
                    // ~2.3 days at the measured 13 ms each.
                    // It runs against a truncated building_model_component, so every row it writes is the only row
                    // for its building and no cleanup follows it. Truncating also restores the completeness gate:
                    // while legacy rows remain, a building the run skips still answers with its old row, so a
                    // missing-model count proves nothing - which is why voivodeship 16 had to be checked through
                    // the superseded count instead.
                    // 16 (opolskie) was the scale test that earned this scope: 448 607 buildings across 12 parts in
                    // 1 h 32 m on 2026-08-15, no county failed, no building was lost, and the cleanup dry run
                    // afterwards accounted for every one of them. A run that finishes proves nothing on its own -
                    // county 5 modelled 65 % of its buildings and reported success when QuikGraph was missing from
                    // the host - which is why the count is read back rather than the task's own verdict trusted.
                    // Delete BuildingModels_Regeneration_Checkpoint.txt before starting, or voivodeship 16's twelve
                    // parts are skipped as already done when the truncate has just emptied them. Delete the file
                    // rather than turning Resume off, which would restart from the first county after any
                    // interruption. Turn MaxConcurrentRequests down if the server or GUGiK starts refusing.
                    // Scoped from a dialog rather than from defaults written here: the county parts to walk,
                    // the checkpoint behaviour and the report directory are asked for each time the task
                    // starts. The pacing is not - MaxConcurrentRequests and PageSize are set here and only here.
                    result.Add(Visual(new UIBuildingModelsFromDatabasePostTask(gISWebAPIManager)
                    {
                        MaxConcurrentRequests = 8
                    },
                    "Create BuildingModels from database", "Creates BuildingModels for Building2Ds from database based on CityGML Buildings stored in database - the counties, resume and the report directory are asked for when the task starts"));

                    // The solar solve run on this machine instead of the database server (DiGi.GIS.PostgreSQL.UI#48): the same run
                    // and options dialog as the server row, read and written through the GIS Web API by a signed-in user.
                    // Offered whether or not a converter manager is configured - a Client machine has none.
                    result.Add(Visual(new UIWebAPIBuildingSolarRadiationSolveTask(gISWebAPIManager), "Solve building solar radiation (client)", "Solves the annual solar radiation of every building in the chosen county parts on this machine for each neighbour radius (0 = the isolated building) and stores it through the GIS Web API. The counties, radii, ceilings, tile and batch size and a sign-in are asked for when the task is started. Needs stored building models and EPW files, and a user allowed to write solar radiation"));

                    // The acceptance run for the national pass: every voivodeship, 200 references per county.
                    // Missing is a real gate again once the table has been truncated - no legacy row can answer for
                    // a building the regeneration skipped - so it should come back 0.
                    // Scope it and set SampleSize to 0 to read every reference of a county instead of a sample.
                    // The seed stays 20260811 to match the 2026-08-11 baseline, but note the comparison is
                    // aggregate only: the
                    // baseline was drawn from one generator shared across counties, and the 2026-08-14 county part
                    // repair changed three counties from 10 198 / 24 260 / 51 740 references to 1 / 3 / 1, shifting
                    // the draw of every county after them. The per-county seed removes that for future runs; it
                    // cannot retrofit the baseline.
                    result.Add(Visual(new UIBuildingModelsVerificationTask(gISWebAPIManager)
                    {
                        RandomSeed = 20260811,
                        SampleSize = 200
                    },
                    "Verify BuildingModels from database", "Reads BuildingModels stored in database and reports completeness and space enclosure. Read only - nothing is uploaded"));

                    // The estate-wide half of DiGi.GIS.PostgreSQL.UI#13: before regenerating, find which stored
                    // models the storey split filled solid (source courtyard present, stored Footprints carry no
                    // internal edge). It writes the per-county tally and the affected county ids that scope the
                    // regeneration. Read only - nothing is uploaded, and it checkpoints county by county so an
                    // interrupted national pass resumes rather than restarting from the first county.
                    result.Add(Visual(new UIBuildingModelsCourtyardAuditTask(gISWebAPIManager),
                    "Audit BuildingModels for filled courtyards", "Read only: per county, models whose source CityGML GroundSurface has an interior ring but whose stored Footprints have no internal edge - the set the regeneration must run against"));


                    // Scoped from a dialog rather than from defaults written here, and run in another process: the
                    // pipeline needs the machine learning closure, which this application deliberately does not
                    // reach, so the run is handed to DiGi.GIS.YOLO.UI.ConsoleApp instead of hosted here. That runner
                    // authorizes with its own GIS_WebAPI_Client.conf rather than with this one's.
                    //
                    // Offered only where it can actually run. The runner is an optional part of the deployment - a
                    // database host that will never score a building is deployed without it - and a row whose only
                    // possible outcome is "no executable found" is worse than no row at all, because that is
                    // discovered after the counties have been chosen and the imagery scoped.
                    //
                    // Resolved once here and handed to the task, so it does not probe a second time and cannot end
                    // up running something other than what the row was offered for.
                    if (Query.YearBuiltPredictionConsoleAppPath(yearBuiltPredictionConsoleAppPath) is string path_YearBuiltPredictionConsoleApp)
                    {
                        result.Add(Visual(new UIYearBuiltPredictionsTask(gISWebAPIManager) { ConsoleAppPath = path_YearBuiltPredictionConsoleApp }, "Predict year built", "Runs the Year Built prediction pipeline over the chosen counties - exports the orthophoto imagery, scores it with the frozen detector and stores the predicted construction year. The counties, the scratch directory, the interpreter, the request concurrency and the scratch cleanup are asked for when the task is started; every run writes the detections, the year built data and the predicted year built column"));

                        // The same runner hosts the training mode (--train), so the row is offered on the same
                        // condition and handed the same resolved path.
                        result.Add(Visual(new UIYOLOTrainingTask(gISWebAPIManager) { ConsoleAppPath = path_YearBuiltPredictionConsoleApp }, "Train YOLO detector", "Retrains the YOLO building detector - dataset build, label check, training, validation on the Test split and the detector evaluation that gates the new weights. Re-train continues from model.pt and appends the chosen counties to the existing dataset; Start from yolo26x.pt builds a new dataset. The inputs are asked for when the task is started; model.pt is never overwritten"));
                    }

                    result.Add(Visual(new UIOrtoDatasFromFilePostTask(gISWebAPIManager)
                    {
                        SerializableObjectsPostOptions = new SerializableObjectsPostOptions()
                        {
                            BatchMemorySize = 10 * 1024 * 1024, // 10 MB
                        }
                    },
                    "Upload OrtoDatas from file", "Uploads OrtoDatas from file to the server"));
                }
            }

#pragma warning disable CA1309 // menu order shown to the user: the culture-aware order it always had
            result.Sort((x, y) => string.Compare(x.Name!, y.Name, StringComparison.CurrentCulture));
#pragma warning restore CA1309

            return result;
        }
    }
}
