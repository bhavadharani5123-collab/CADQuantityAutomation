using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace CADQuantityAutomation.UI;

public partial class PdfViewerWindow : Window
{
    private readonly string _pdfPath;

    public PdfViewerWindow(string pdfPath)
    {
        InitializeComponent();
        _pdfPath = pdfPath;
        Loaded += PdfViewerWindow_Loaded;
    }

    private void PdfViewerWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            FilePathText.Text = _pdfPath;

            if (File.Exists(_pdfPath))
            {
                // Load PDF in the embedded browser control
                Uri uri = new Uri(_pdfPath);
                PdfBrowser.Navigate(uri);
                StatusLabel.Text = $"Showing: {Path.GetFileName(_pdfPath)}";
            }
            else
            {
                StatusLabel.Text = "PDF file not found.";
            }
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Error loading PDF: {ex.Message}";
        }
    }

    private void SaveAs_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "PDF Document (*.pdf)|*.pdf",
                FileName = Path.GetFileName(_pdfPath),
                DefaultExt = ".pdf"
            };

            if (sfd.ShowDialog() == true)
            {
                File.Copy(_pdfPath, sfd.FileName, true);
                StatusLabel.Text = $"Saved to: {sfd.FileName}";
                MessageBox.Show($"Report successfully saved to:\n{sfd.FileName}", "Report Saved", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error saving PDF: {ex.Message}", "Save Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void OpenExternal_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (File.Exists(_pdfPath))
            {
                Process.Start(new ProcessStartInfo(_pdfPath) { UseShellExecute = true });
                StatusLabel.Text = "Opened in default system viewer.";
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not launch external viewer: {ex.Message}", "Open Error", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Print_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            // Open in default viewer with print intent or shell print
            ProcessStartInfo psi = new ProcessStartInfo(_pdfPath)
            {
                Verb = "print",
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden,
                UseShellExecute = true
            };
            Process.Start(psi);
            StatusLabel.Text = "Print request sent.";
        }
        catch
        {
            // Fallback: Open file so user can print from their viewer
            OpenExternal_Click(sender, e);
        }
    }

    private void Close_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
