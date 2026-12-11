using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using Autodesk.Windows;
using CADQuantityAutomation.Services;
using CADQuantityAutomation.UI;
using CADQuantityAutomation.Utils;

namespace CADQuantityAutomation.Commands;

/// <summary>
/// Registers AutoCAD commands:
///   QTYBOX    — interactive quantity takeoff
///   QTYRIBBON — force-create the ribbon button
///   QTYDEBUG  — dump ribbon tab IDs for diagnostics
/// </summary>
public class QuantityCommand
{
    // ─────────────────────────────────────────────────────────────────────────
    // QTYBOX — main command
    // ─────────────────────────────────────────────────────────────────────────
    [CommandMethod("QTYBOX")]
    public void QuantityBox()
    {
        Document? document = Application.DocumentManager.MdiActiveDocument;
        if (document == null) return;

        Editor editor = document.Editor;

        try
        {
            editor.WriteMessage("\n======================================");
            editor.WriteMessage("\n       CAD QUANTITY AUTOMATION");
            editor.WriteMessage("\n======================================");

            SelectionService selectionService = new SelectionService(editor);

            if (!selectionService.GetBox(out var firstPoint, out var secondPoint))
            {
                editor.WriteMessage("\nQuantity box cancelled.");
                Logger.Info("QTYBOX cancelled by user.");
                return;
            }

            editor.WriteMessage("\nAnalyzing elements...");
            Logger.Info("QTYBOX analysis started.");

            QuantityService quantityService = new QuantityService();
            var report = quantityService.Analyze(document.Database, firstPoint, secondPoint);

            editor.WriteMessage($"\nFound {report.TotalEntities} entities.");

            QuantityWindow window = new QuantityWindow(report);
            Application.ShowModelessWindow(window);

            Logger.Info("QTYBOX completed successfully.");
        }
        catch (System.Exception ex)
        {
            editor.WriteMessage($"\nQTYBOX Error: {ex.Message}");
            Logger.Error("QTYBOX unhandled exception.", ex);
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    // QTYRIBBON — force-create or refresh the ribbon button
    // ─────────────────────────────────────────────────────────────────────────
    [CommandMethod("QTYRIBBON")]
    public void QuantityRibbon()
    {
        Document? document = Application.DocumentManager.MdiActiveDocument;
        if (document == null) return;

        Editor editor = document.Editor;
        try
        {
            if (ComponentManager.Ribbon == null)
            {
                editor.WriteMessage("\nRibbon is not available. Please make sure the Ribbon is turned on (type 'RIBBON').");
                return;
            }

            bool success = RibbonManager.CreateQuantityCheckTab();
            if (success)
            {
                editor.WriteMessage("\nQuantityCheck tab created and activated successfully.");
            }
        }
        catch (System.Exception ex)
        {
            editor.WriteMessage($"\nError creating Ribbon tab: {ex.Message}");
            Logger.Error("QTYRIBBON error.", ex);
        }
    }

    // ─────────────────────────────────────────────────────────────────────────
    // QTYDEBUG — print all ribbon tab IDs/titles to the command line
    //            Use this when the button doesn't appear: it reveals the real
    //            tab ID that AutoCAD uses on your machine.
    // ─────────────────────────────────────────────────────────────────────────
    [CommandMethod("QTYDEBUG")]
    public void QuantityDebug()
    {
        Document? document = Application.DocumentManager.MdiActiveDocument;
        if (document == null) return;

        Editor editor = document.Editor;
        try
        {
            RibbonControl? ribbon = ComponentManager.Ribbon;
            if (ribbon == null)
            {
                editor.WriteMessage("\n[QTYDEBUG] Ribbon is NULL — ribbon may be hidden or not loaded.");
                return;
            }

            editor.WriteMessage($"\n[QTYDEBUG] Ribbon found. Total tabs: {ribbon.Tabs.Count}");
            editor.WriteMessage("\n-------------------------------------------");

            foreach (RibbonTab tab in ribbon.Tabs)
            {
                editor.WriteMessage($"\n  Tab: '{tab.Title}' | Id='{tab.Id}' | Visible={tab.IsVisible}");
                foreach (RibbonPanel panel in tab.Panels)
                {
                    editor.WriteMessage($"\n    Panel: '{panel.Source?.Title}' | Id='{panel.Source?.Id}'");
                }
            }

            editor.WriteMessage("\n-------------------------------------------");
            editor.WriteMessage("\nLog file: %TEMP%\\CADQuantityAutomation.log");
        }
        catch (System.Exception ex)
        {
            editor.WriteMessage($"\n[QTYDEBUG] Error: {ex.Message}");
        }
    }
}
