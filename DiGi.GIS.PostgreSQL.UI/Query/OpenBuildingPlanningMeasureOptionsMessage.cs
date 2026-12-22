using DiGi.GIS.PostgreSQL.Classes;
using System;
using System.Collections.Generic;

namespace DiGi.GIS.PostgreSQL.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Names why a set of open building planning measure options cannot start a run, or answers null when it can (DiGi-Organization/DiGi.GIS.PostgreSQL#128).
        /// <para>Asked while the options dialog is still open, and again by the tray task, so a run that would be refused or would compute nothing is named before it starts. The checks, in order: the datasets (null is BDOT10k and all five footprint datasets; an empty set, GHS-OBAT - centroids - or an unknown key is refused), the minimum areas (at least one, each 0 or more), the grid cell sizes (each above 0; none computes no grid), the search distance (above 0) and exactly one scope form - a county list or a bounding box with an area.</para>
        /// </summary>
        /// <param name="postgreSQLOpenBuildingPlanningMeasureTaskOptions">The options to check, or null.</param>
        /// <returns>The message naming the first problem found, or null when the options can start a run.</returns>
        public static string? OpenBuildingPlanningMeasureOptionsMessage(PostgreSQLOpenBuildingPlanningMeasureTaskOptions? postgreSQLOpenBuildingPlanningMeasureTaskOptions)
        {
            if (postgreSQLOpenBuildingPlanningMeasureTaskOptions is null)
            {
                return "No options were given.";
            }

            if (postgreSQLOpenBuildingPlanningMeasureTaskOptions.DatasetKeys is HashSet<string> datasetKeys)
            {
                if (datasetKeys.Count == 0)
                {
                    return "No dataset was chosen.";
                }

                foreach (string datasetKey in datasetKeys)
                {
                    // Exactly as the core task takes them: lower case, no spaces around.
                    if (datasetKey is "eubucco" or "overture" or "osm" or "dbsm" or "microsoft" || string.Equals(datasetKey, PostgreSQL.Constants.OpenBuildingPlanningMeasure.DatasetKey_BDOT10k, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    if (string.Equals(PostgreSQL.Query.OpenBuildingTableName(datasetKey), PostgreSQL.Constants.TableName.GHS_OBAT_Building, StringComparison.Ordinal))
                    {
                        return "GHS-OBAT holds centroids, not footprints, and has no planning measures.";
                    }

                    return $"The dataset key {datasetKey ?? "(null)"} names no footprint dataset.";
                }
            }

            if (postgreSQLOpenBuildingPlanningMeasureTaskOptions.MinAreas is not HashSet<double> minAreas || minAreas.Count == 0)
            {
                return "At least one minimum area is needed - 0 keeps every footprint.";
            }

            foreach (double minArea in minAreas)
            {
                if (!double.IsFinite(minArea) || minArea < 0)
                {
                    return "A minimum area has to be 0 or more square metres.";
                }
            }

            foreach (int cellSize in postgreSQLOpenBuildingPlanningMeasureTaskOptions.CellSizes ?? [])
            {
                if (cellSize <= 0)
                {
                    return "A grid cell size has to be more than 0 metres.";
                }
            }

            if (!double.IsFinite(postgreSQLOpenBuildingPlanningMeasureTaskOptions.MaxSearchDistance) || postgreSQLOpenBuildingPlanningMeasureTaskOptions.MaxSearchDistance <= 0)
            {
                return "The search distance has to be more than 0 metres.";
            }

            bool hasCountyScope = postgreSQLOpenBuildingPlanningMeasureTaskOptions.CountyIds is not null && postgreSQLOpenBuildingPlanningMeasureTaskOptions.CountyIds.Count != 0;
            bool hasBoundingBoxScope = postgreSQLOpenBuildingPlanningMeasureTaskOptions.BoundingBox2D is not null;

            if (hasCountyScope == hasBoundingBoxScope)
            {
                return "The scope has to be a county list or a bounding box, exactly one of the two.";
            }

            if (postgreSQLOpenBuildingPlanningMeasureTaskOptions.BoundingBox2D is Geometry.Planar.Classes.BoundingBox2D boundingBox2D && (boundingBox2D.Min.X == boundingBox2D.Max.X || boundingBox2D.Min.Y == boundingBox2D.Max.Y))
            {
                // A zero-area box resolves to no county part: a finished run that computed nothing.
                return "The bounding box has no area - x1 differs from x2, and y1 from y2.";
            }

            return null;
        }
    }
}
