using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using CADQuantityAutomation.Models;
using CADQuantityAutomation.Utils;

namespace CADQuantityAutomation.Services;

/// <summary>
/// Core quantity engine.
/// Iterates Model Space, filters entities that overlap the user-drawn box,
/// groups them by type / layer / block name, and builds a QuantityReport.
/// </summary>
public class QuantityService
{
    private readonly EntityAnalyzer _analyzer = new();

    public QuantityReport Analyze(
        Database database,
        Point3d  firstPoint,
        Point3d  secondPoint)
    {
        QuantityReport report = new();

        double minX = Math.Min(firstPoint.X, secondPoint.X);
        double maxX = Math.Max(firstPoint.X, secondPoint.X);
        double minY = Math.Min(firstPoint.Y, secondPoint.Y);
        double maxY = Math.Max(firstPoint.Y, secondPoint.Y);

        Logger.Info(
            $"Analyzing box: ({minX:F2},{minY:F2}) → ({maxX:F2},{maxY:F2})");

        using Transaction transaction =
            database.TransactionManager.StartTransaction();

        BlockTable blockTable =
            transaction.GetObject(
                database.BlockTableId,
                OpenMode.ForRead) as BlockTable
            ?? throw new InvalidOperationException(
                "Unable to access Block Table.");

        BlockTableRecord modelSpace =
            transaction.GetObject(
                blockTable[BlockTableRecord.ModelSpace],
                OpenMode.ForRead) as BlockTableRecord
            ?? throw new InvalidOperationException(
                "Unable to access Model Space.");

        Dictionary<string, QuantityItem> quantities = new();

        foreach (ObjectId objectId in modelSpace)
        {
            if (!objectId.IsValid)
                continue;

            Entity? entity =
                transaction.GetObject(
                    objectId,
                    OpenMode.ForRead,
                    false) as Entity;

            if (entity == null)
                continue;

            if (!IsInsideBox(entity, minX, minY, maxX, maxY))
                continue;

            string type      = _analyzer.GetEntityType(entity);
            string layer     = entity.Layer ?? string.Empty;
            string blockName = string.Empty;

            if (entity is BlockReference block)
                blockName = _analyzer.GetBlockName(block, transaction);

            string key = $"{type}|{layer}|{blockName}";

            if (!quantities.TryGetValue(key, out QuantityItem? item))
            {
                item = new QuantityItem
                {
                    Category  = GetCategory(type),
                    Type      = type,
                    Layer     = layer,
                    BlockName = blockName,
                    Quantity  = 0
                };

                quantities.Add(key, item);
            }

            item.Quantity++;

            // Accumulate curve length where the entity supports it.
            if (entity is Curve curve)
            {
                try
                {
                    item.Length +=
                        curve.GetDistanceAtParameter(curve.EndParam);
                }
                catch
                {
                    // Some curve subtypes (e.g. splines) may not expose EndParam.
                }
            }
        }

        transaction.Commit();

        Logger.Info(
            $"Found {quantities.Values.Sum(x => x.Quantity)} entities " +
            $"across {quantities.Count} groups.");

        report.Items =
            quantities.Values
                .OrderBy(x => x.Category)
                .ThenBy(x => x.Type)
                .ThenBy(x => x.BlockName)
                .ToList();

        return report;
    }

    // ---------------------------------------------------------------------------
    // Private helpers
    // ---------------------------------------------------------------------------

    /// <summary>
    /// True when the entity's bounding box overlaps (intersects) the quantity box.
    /// Version 2 will add Completely-Inside and Center-Point modes.
    /// </summary>
    private static bool IsInsideBox(
        Entity entity,
        double minX,
        double minY,
        double maxX,
        double maxY)
    {
        try
        {
            Extents3d ext = entity.GeometricExtents;

            return
                ext.MaxPoint.X >= minX &&
                ext.MinPoint.X <= maxX &&
                ext.MaxPoint.Y >= minY &&
                ext.MinPoint.Y <= maxY;
        }
        catch
        {
            return false;
        }
    }

    private static string GetCategory(string entityType) =>
        entityType switch
        {
            "BlockReference" => "Blocks",
            "Line"           => "Geometry",
            "Polyline"       => "Geometry",
            "Polyline2D"     => "Geometry",
            "Polyline3D"     => "Geometry",
            "Circle"         => "Geometry",
            "Arc"            => "Geometry",
            "Solid"          => "Geometry",
            "Text"           => "Annotation",
            "MText"          => "Annotation",
            "Dimension"      => "Annotation",
            "Hatch"          => "Hatch",
            _                => "Other"
        };
}
