using Autodesk.AutoCAD.Runtime;
using CADQuantityAutomation.UI;
using CADQuantityAutomation.Utils;

[assembly: ExtensionApplication(typeof(CADQuantityAutomation.App.AppMain))]

namespace CADQuantityAutomation.App;

/// <summary>
/// AutoCAD extension entry point.
/// Automatically executes upon NETLOAD to register Ribbon buttons and initialize services.
/// </summary>
public class AppMain : IExtensionApplication
{
    public void Initialize()
    {
        try
        {
            Logger.Info("CAD Quantity Automation plugin loading...");
            RibbonManager.InitializeRibbon();
            Logger.Info("CAD Quantity Automation plugin initialized successfully.");
        }
        catch (System.Exception ex)
        {
            Logger.Error("Error during plugin initialization.", ex);
        }
    }

    public void Terminate()
    {
        Logger.Info("CAD Quantity Automation plugin unloaded.");
    }
}
