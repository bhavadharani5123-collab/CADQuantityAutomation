using System.Text;
using System.Windows;
using System.Windows.Controls;
using CADQuantityAutomation.Models;

namespace CADQuantityAutomation.UI;

public partial class QuantityWindow : Window
{
    private readonly QuantityReport _report;

    public QuantityWindow(QuantityReport report)
    {
        InitializeComponent();
        _report = report;
        LoadData();
    }

    // ──────────────────────────────────────────────────────────
    // Data loading
    // ──────────────────────────────────────────────────────────

    private void LoadData()
    {
        QuantityGrid.ItemsSource    = _report.Items;
        TotalElementsText.Text      = _report.TotalEntities.ToString();
        CategoryCountText.Text      = _report.Items
                                             .Select(x => x.Category)
                                             .Distinct()
                                             .Count()
                                             .ToString();
        UniqueTypesText.Text        = _report.Items
                                             .Select(x => x.Type)
                                             .Distinct()
                                             .Count()
                                             .ToString();

        StatusText.Text =
            $"Showing {_report.Items.Count} groups · " +
            $"{_report.TotalEntities} entities total";
    }

    // ──────────────────────────────────────────────────────────
    // Live search / filter
    // ──────────────────────────────────────────────────────────

    private void SearchBox_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        string query =
            SearchBox.Text.Trim().ToUpperInvariant();

        if (string.IsNullOrEmpty(query))
        {
            QuantityGrid.ItemsSource = _report.Items;
            StatusText.Text =
                $"Showing {_report.Items.Count} groups · " +
                $"{_report.TotalEntities} entities total";
            return;
        }

        var filtered = _report.Items
            .Where(i =>
                i.Category.ToUpperInvariant().Contains(query)  ||
                i.Type.ToUpperInvariant().Contains(query)       ||
                i.Layer.ToUpperInvariant().Contains(query)      ||
                i.BlockName.ToUpperInvariant().Contains(query))
            .ToList();

        QuantityGrid.ItemsSource = filtered;
        StatusText.Text =
            $"Filtered: {filtered.Count} groups · " +
            $"{filtered.Sum(x => x.Quantity)} entities";
    }

    // ──────────────────────────────────────────────────────────
    // Button handlers
    // ──────────────────────────────────────────────────────────

    private void ViewPdf_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            StatusText.Text = "Generating PDF report...";
            var pdfService = new Services.PdfReportService();
            string pdfPath = pdfService.GeneratePdf(_report);

            PdfViewerWindow viewer = new PdfViewerWindow(pdfPath);
            viewer.Owner = this;
            viewer.ShowDialog();

            StatusText.Text = "✓ PDF Report opened.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"PDF generation error: {ex.Message}";
            MessageBox.Show($"Could not generate PDF: {ex.Message}", "PDF Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ExportPdf_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var sfd = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PDF Document (*.pdf)|*.pdf",
                FileName = $"CAD_Quantity_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
                DefaultExt = ".pdf"
            };

            if (sfd.ShowDialog() == true)
            {
                StatusText.Text = "Exporting PDF...";
                var pdfService = new Services.PdfReportService();
                pdfService.GeneratePdf(_report, outputPath: sfd.FileName);

                StatusText.Text = $"✓ PDF exported: {System.IO.Path.GetFileName(sfd.FileName)}";
                
                var result = MessageBox.Show($"PDF successfully exported to:\n{sfd.FileName}\n\nWould you like to open it now?", "PDF Exported", MessageBoxButton.YesNo, MessageBoxImage.Information);
                if (result == MessageBoxResult.Yes)
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
                }
            }
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Export error: {ex.Message}";
            MessageBox.Show($"Could not export PDF: {ex.Message}", "Export Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void CopyCsv_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            StringBuilder sb = new();
            sb.AppendLine("Category,Type,BlockName,Layer,Quantity,Length");

            foreach (QuantityItem item in _report.Items)
            {
                sb.AppendLine(
                    $"\"{item.Category}\"," +
                    $"\"{item.Type}\"," +
                    $"\"{item.BlockName}\"," +
                    $"\"{item.Layer}\"," +
                    $"{item.Quantity}," +
                    $"{item.Length:F2}");
            }

            Clipboard.SetText(sb.ToString());
            StatusText.Text = "✓ CSV copied to clipboard.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Copy failed: {ex.Message}";
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e) =>
        Close();
}
