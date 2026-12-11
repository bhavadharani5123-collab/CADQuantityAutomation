using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;

namespace CADQuantityAutomation.Services;

/// <summary>
/// Prompts the user to pick two corners of a quantity box
/// with real-time rubberband rectangle visual feedback.
/// </summary>
public class SelectionService
{
    private readonly Editor _editor;

    public SelectionService(Editor editor)
    {
        _editor = editor;
    }

    /// <summary>
    /// Interactively prompts the user for first corner, then opposite corner
    /// using AutoCAD's native GetCorner rubberband box.
    /// </summary>
    public bool GetBox(
        out Point3d firstPoint,
        out Point3d secondPoint)
    {
        firstPoint  = Point3d.Origin;
        secondPoint = Point3d.Origin;

        // 1. Pick First Corner
        PromptPointOptions firstOptions = new PromptPointOptions("\nSpecify first corner of quantity box: ")
        {
            AllowNone = false
        };

        PromptPointResult first = _editor.GetPoint(firstOptions);
        if (first.Status != PromptStatus.OK)
            return false;

        // 2. Pick Opposite Corner (Draws dynamic dashed rubberband box in CAD)
        PromptCornerOptions cornerOptions = new PromptCornerOptions(
            "\nSpecify opposite corner of quantity box: ",
            first.Value)
        {
            AllowNone = false,
            UseDashedLine = true
        };

        PromptPointResult second = _editor.GetCorner(cornerOptions);
        if (second.Status != PromptStatus.OK)
            return false;

        firstPoint  = first.Value;
        secondPoint = second.Value;

        return true;
    }
}
