using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.Windows;
using CADQuantityAutomation.Utils;
using AcApp = Autodesk.AutoCAD.ApplicationServices.Application;
using WinPoint = System.Windows.Point;
using WinRect = System.Windows.Rect;

namespace CADQuantityAutomation.UI;

/// <summary>
/// Creates and maintains the dedicated 'QuantityCheck' ribbon tab in AutoCAD.
/// </summary>
public static class RibbonManager
{
    public const string TabId     = "QUANTITYCHECK_TAB_ID";
    public const string TabTitle  = "QuantityCheck";
    public const string PanelId   = "QUANTITYCHECK_PANEL_ID";
    public const string ButtonId  = "QUANTITYCHECK_QTYBOX_BTN_ID";

    private static bool _idleSubscribed;

    public static void InitializeRibbon()
    {
        try
        {
            if (ComponentManager.Ribbon != null)
            {
                CreateQuantityCheckTab();
            }
            else
            {
                if (!_idleSubscribed)
                {
                    _idleSubscribed = true;
                    AcApp.Idle += OnApplicationIdle;
                }
            }
        }
        catch (System.Exception ex)
        {
            Logger.Error("InitializeRibbon failed.", ex);
        }
    }

    private static void OnApplicationIdle(object? sender, System.EventArgs e)
    {
        try
        {
            if (ComponentManager.Ribbon != null)
            {
                AcApp.Idle -= OnApplicationIdle;
                _idleSubscribed = false;
                CreateQuantityCheckTab();
            }
        }
        catch (System.Exception ex)
        {
            Logger.Error("OnApplicationIdle failed.", ex);
        }
    }

    /// <summary>
    /// Creates a dedicated QuantityCheck tab on the AutoCAD ribbon,
    /// adds the Quantity Takeoff panel with the QTYBOX button, and activates the tab.
    /// </summary>
    public static bool CreateQuantityCheckTab()
    {
        try
        {
            RibbonControl? ribbon = ComponentManager.Ribbon;
            if (ribbon == null)
            {
                WriteMessage("\n[QuantityCheck] Ribbon control is not ready. Try running QTYRIBBON in a moment.");
                return false;
            }

            // 1. Check if tab already exists, remove it if recreating
            RibbonTab? existingTab = ribbon.FindTab(TabId);
            if (existingTab != null)
            {
                ribbon.Tabs.Remove(existingTab);
            }

            // Also check by title
            existingTab = ribbon.Tabs.FirstOrDefault(t => string.Equals(t.Title, TabTitle, StringComparison.OrdinalIgnoreCase));
            if (existingTab != null)
            {
                ribbon.Tabs.Remove(existingTab);
            }

            // 2. Create the QuantityCheck Tab
            RibbonTab tab = new RibbonTab
            {
                Title     = TabTitle,
                Id        = TabId,
                IsVisible = true
            };

            // 3. Create the Panel Source and Panel
            RibbonPanelSource panelSource = new RibbonPanelSource
            {
                Title = "Quantity Takeoff",
                Id    = PanelId
            };

            RibbonPanel panel = new RibbonPanel
            {
                Source    = panelSource,
                IsVisible = true
            };

            // 4. Create the Quantity Box Button
            RibbonButton qtyButton = new RibbonButton
            {
                Id             = ButtonId,
                Name           = "QuantityBoxButton",
                Text           = "Quantity\nBox",
                ShowText       = true,
                ShowImage      = true,
                IsEnabled      = true,
                IsVisible      = true,
                Size           = RibbonItemSize.Large,
                Orientation    = Orientation.Vertical,
                CommandHandler = new RibbonButtonCommandHandler(),
                ToolTip        = new RibbonToolTip
                {
                    Title   = "Quantity Box Takeoff (QTYBOX)",
                    Content = "Select a box area in the drawing to automatically count, classify, and calculate quantities of all entities."
                },
                LargeImage     = CreateIcon(32, 32),
                Image          = CreateIcon(16, 16)
            };

            panelSource.Items.Add(qtyButton);
            tab.Panels.Add(panel);
            ribbon.Tabs.Add(tab);

            // 5. Activate our new tab immediately
            tab.IsActive = true;
            ribbon.ActiveTab = tab;

            WriteMessage("\n==================================================");
            WriteMessage("\n  [CAD Quantity Automation] Loaded Successfully!");
            WriteMessage($"\n  -> Tab '{TabTitle}' added and activated.");
            WriteMessage("\n  -> Type 'QTYBOX' or click the ribbon button to start.");
            WriteMessage("\n==================================================");

            Logger.Info($"QuantityCheck tab successfully created and activated.");
            return true;
        }
        catch (System.Exception ex)
        {
            Logger.Error("CreateQuantityCheckTab failed.", ex);
            WriteMessage($"\n[QuantityCheck Error] {ex.Message}");
            return false;
        }
    }

    private static void WriteMessage(string message)
    {
        try
        {
            Document? doc = AcApp.DocumentManager.MdiActiveDocument;
            doc?.Editor.WriteMessage(message);
        }
        catch { }
    }

    /// <summary>
    /// Command handler for ribbon buttons to send command strings to AutoCAD editor.
    /// </summary>
    private sealed class RibbonButtonCommandHandler : ICommand
    {
        public bool CanExecute(object? parameter) => true;

        public void Execute(object? parameter)
        {
            try
            {
                Document? doc = AcApp.DocumentManager.MdiActiveDocument;
                if (doc != null)
                {
                    doc.SendStringToExecute("QTYBOX ", true, false, false);
                }
            }
            catch (System.Exception ex)
            {
                Logger.Error("Ribbon button execution error.", ex);
            }
        }

        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }
    }

    /// <summary>
    /// Creates a crisp vector BitmapSource icon for the ribbon button.
    /// </summary>
    private static BitmapSource CreateIcon(int width, int height)
    {
        DrawingVisual visual = new DrawingVisual();
        using (DrawingContext dc = visual.RenderOpen())
        {
            // Background gradient box
            Rect rect = new Rect(0.5, 0.5, width - 1, height - 1);
            LinearGradientBrush bgBrush = new LinearGradientBrush(
                Color.FromRgb(30, 110, 230),
                Color.FromRgb(10, 50, 160),
                90.0);

            dc.DrawRoundedRectangle(bgBrush, null, rect, 3.5, 3.5);

            // White border
            Pen borderPen = new Pen(new SolidColorBrush(Color.FromRgb(180, 215, 255)), 0.8);
            dc.DrawRoundedRectangle(null, borderPen, new Rect(1, 1, width - 2, height - 2), 2.5, 2.5);

            // Green dashed selection box
            double pad = width * 0.18;
            Pen dashPen = new Pen(new SolidColorBrush(Color.FromRgb(52, 211, 153)), width > 20 ? 1.4 : 0.9)
            {
                DashStyle = new DashStyle(new double[] { 2.5, 1.5 }, 0)
            };
            dc.DrawRectangle(null, dashPen, new Rect(pad, pad, width - pad * 2, height - pad * 2));

            // White count lines
            Pen linePen = new Pen(new SolidColorBrush(Color.FromRgb(255, 255, 255)), width > 20 ? 1.3 : 0.8);
            double left = width * 0.28;
            double[] lengths = { 0.44, 0.32, 0.38 };
            for (int i = 0; i < 3; i++)
            {
                double y = height * (0.33 + i * 0.14);
                dc.DrawLine(linePen, new WinPoint(left, y), new WinPoint(left + width * lengths[i], y));
            }

            // Green Sigma symbol in bottom right
            if (width >= 24)
            {
                double badgeSize = width * 0.30;
                double bx = width - badgeSize - width * 0.08;
                double by = height - badgeSize - height * 0.08;

                dc.DrawEllipse(
                    new SolidColorBrush(Color.FromArgb(230, 52, 211, 153)),
                    null,
                    new WinPoint(bx + badgeSize / 2, by + badgeSize / 2),
                    badgeSize / 2, badgeSize / 2);

                FormattedText ft = new FormattedText(
                    "Σ",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Windows.FlowDirection.LeftToRight,
                    new Typeface("Arial Bold"),
                    badgeSize * 0.72,
                    Brushes.White,
                    1.0);

                dc.DrawText(ft, new WinPoint(bx + badgeSize / 2 - ft.Width / 2, by + badgeSize / 2 - ft.Height / 2));
            }
        }

        RenderTargetBitmap rtb = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        rtb.Render(visual);
        rtb.Freeze();
        return rtb;
    }
}
