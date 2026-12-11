using Autodesk.AutoCAD.DatabaseServices;

namespace CADQuantityAutomation.Services;

/// <summary>
/// Maps AutoCAD entity runtime types to human-readable category names
/// and extracts block definition names from block references.
/// </summary>
public class EntityAnalyzer
{
    /// <summary>
    /// Returns a display-friendly type name for any AutoCAD entity.
    /// Unknown types fall back to the CLR type name.
    /// </summary>
    public string GetEntityType(Entity entity)
    {
        return entity switch
        {
            BlockReference => "BlockReference",
            Line           => "Line",
            Polyline       => "Polyline",
            Polyline2d     => "Polyline2D",
            Polyline3d     => "Polyline3D",
            Circle         => "Circle",
            Arc            => "Arc",
            DBText         => "Text",
            MText          => "MText",
            Dimension      => "Dimension",
            Hatch          => "Hatch",
            Solid          => "Solid",
            _              => entity.GetType().Name
        };
    }

    /// <summary>
    /// Returns the block definition name for a BlockReference.
    /// Anonymous (dynamic) blocks show their effective name when available.
    /// </summary>
    public string GetBlockName(
        BlockReference block,
        Transaction    transaction)
    {
        try
        {
            // For dynamic blocks, prefer the effective (visible) name.
            if (block.IsDynamicBlock)
            {
                BlockTableRecord dynRecord =
                    transaction.GetObject(
                        block.DynamicBlockTableRecord,
                        OpenMode.ForRead) as BlockTableRecord
                    ?? throw new InvalidOperationException();

                return dynRecord.Name;
            }

            BlockTableRecord record =
                transaction.GetObject(
                    block.BlockTableRecord,
                    OpenMode.ForRead) as BlockTableRecord
                ?? throw new InvalidOperationException();

            return record.Name;
        }
        catch
        {
            return "Unknown";
        }
    }
}
