using System;
using System.IO;
using System.Linq;
using CADQuantityAutomation.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace CADQuantityAutomation.Services;

/// <summary>
/// Generates professional PDF takeoff reports from QuantityReport data.
/// </summary>
public class PdfReportService
{
    private static readonly BaseColor PrimaryBlue = new BaseColor(30, 90, 200);
    private static readonly BaseColor DarkNavy    = new BaseColor(25, 30, 45);
    private static readonly BaseColor AccentGreen = new BaseColor(40, 167, 69);
    private static readonly BaseColor LightBg     = new BaseColor(245, 247, 250);
    private static readonly BaseColor AlternateBg = new BaseColor(238, 242, 246);
    private static readonly BaseColor BorderGray  = new BaseColor(218, 225, 233);
    private static readonly BaseColor TextDark    = new BaseColor(45, 55, 72);
    private static readonly BaseColor TextMuted   = new BaseColor(113, 128, 150);

    public string GeneratePdf(QuantityReport report, string? drawingName = null, string? outputPath = null)
    {
        if (string.IsNullOrEmpty(outputPath))
        {
            string fileName = $"CAD_Quantity_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
            outputPath = Path.Combine(Path.GetTempPath(), fileName);
        }

        using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            using (Document doc = new Document(PageSize.A4, 36, 36, 40, 40))
            {
                PdfWriter writer = PdfWriter.GetInstance(doc, fs);
                writer.PageEvent = new PdfHeaderFooterEvent();
                doc.Open();

                // ── 1. Title Banner ──────────────────────────────────────────
                PdfPTable titleTable = new PdfPTable(1) { WidthPercentage = 100 };
                PdfPCell titleCell = new PdfPCell
                {
                    BackgroundColor = DarkNavy,
                    Padding = 14,
                    Border = Rectangle.NO_BORDER
                };

                Paragraph titlePara = new Paragraph("CAD QUANTITY TAKEOFF REPORT", 
                    FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, BaseColor.WHITE))
                {
                    Alignment = Element.ALIGN_LEFT
                };
                titleCell.AddElement(titlePara);

                string sub = $"Drawing: {drawingName ?? "Active Drawing"}  |  Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}";
                Paragraph subPara = new Paragraph(sub, 
                    FontFactory.GetFont(FontFactory.HELVETICA, 9, new BaseColor(180, 195, 215)))
                {
                    SpacingBefore = 4
                };
                titleCell.AddElement(subPara);
                titleTable.AddCell(titleCell);
                doc.Add(titleTable);

                doc.Add(new Paragraph(" ") { SpacingAfter = 8 });

                // ── 2. Summary KPI Cards ─────────────────────────────────────
                PdfPTable kpiTable = new PdfPTable(3) { WidthPercentage = 100 };
                kpiTable.SetWidths(new float[] { 1f, 1f, 1f });

                int totalElements = report.TotalEntities;
                int categoryCount = report.Items.Select(x => x.Category).Distinct().Count();
                int typeCount     = report.Items.Select(x => x.Type).Distinct().Count();
                double totalLength = report.Items.Sum(x => x.Length);

                AddKpiCard(kpiTable, "TOTAL ELEMENTS", totalElements.ToString(), AccentGreen);
                AddKpiCard(kpiTable, "CATEGORIES", categoryCount.ToString(), PrimaryBlue);
                AddKpiCard(kpiTable, "UNIQUE TYPES", typeCount.ToString(), new BaseColor(245, 158, 11));

                doc.Add(kpiTable);
                doc.Add(new Paragraph(" ") { SpacingAfter = 12 });

                // ── 3. Detail Data Table ─────────────────────────────────────
                PdfPTable dataTable = new PdfPTable(6) { WidthPercentage = 100 };
                dataTable.SetWidths(new float[] { 2.2f, 2.2f, 3.2f, 2.8f, 1.2f, 1.8f });
                dataTable.HeaderRows = 1;

                // Headers
                string[] headers = { "Category", "Type", "Block Name", "Layer", "Qty", "Length (m)" };
                foreach (string h in headers)
                {
                    PdfPCell hCell = new PdfPCell(new Phrase(h, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE)))
                    {
                        BackgroundColor = PrimaryBlue,
                        HorizontalAlignment = (h == "Qty" || h == "Length (m)") ? Element.ALIGN_RIGHT : Element.ALIGN_LEFT,
                        Padding = 7,
                        BorderColor = BorderGray
                    };
                    dataTable.AddCell(hCell);
                }

                // Rows
                bool isAlternate = false;
                foreach (QuantityItem item in report.Items)
                {
                    BaseColor rowBg = isAlternate ? AlternateBg : BaseColor.WHITE;
                    isAlternate = !isAlternate;

                    dataTable.AddCell(CreateDataCell(item.Category, rowBg, Element.ALIGN_LEFT, true));
                    dataTable.AddCell(CreateDataCell(item.Type, rowBg, Element.ALIGN_LEFT));
                    dataTable.AddCell(CreateDataCell(string.IsNullOrEmpty(item.BlockName) ? "-" : item.BlockName, rowBg, Element.ALIGN_LEFT));
                    dataTable.AddCell(CreateDataCell(item.Layer, rowBg, Element.ALIGN_LEFT));
                    dataTable.AddCell(CreateDataCell(item.Quantity.ToString(), rowBg, Element.ALIGN_RIGHT, true));
                    dataTable.AddCell(CreateDataCell(item.Length > 0 ? item.Length.ToString("F2") : "-", rowBg, Element.ALIGN_RIGHT));
                }

                // Summary Totals Row
                PdfPCell totalLabelCell = new PdfPCell(new Phrase("TOTAL", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, DarkNavy)))
                {
                    Colspan = 4,
                    BackgroundColor = LightBg,
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    Padding = 7,
                    BorderColor = BorderGray
                };
                dataTable.AddCell(totalLabelCell);

                PdfPCell totalQtyCell = new PdfPCell(new Phrase(totalElements.ToString(), FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, AccentGreen)))
                {
                    BackgroundColor = LightBg,
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    Padding = 7,
                    BorderColor = BorderGray
                };
                dataTable.AddCell(totalQtyCell);

                PdfPCell totalLenCell = new PdfPCell(new Phrase(totalLength > 0 ? totalLength.ToString("F2") : "-", FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, DarkNavy)))
                {
                    BackgroundColor = LightBg,
                    HorizontalAlignment = Element.ALIGN_RIGHT,
                    Padding = 7,
                    BorderColor = BorderGray
                };
                dataTable.AddCell(totalLenCell);

                doc.Add(dataTable);
                doc.Close();
            }
        }

        return outputPath ?? string.Empty;
    }

    private static void AddKpiCard(PdfPTable table, string label, string value, BaseColor accentColor)
    {
        PdfPCell cell = new PdfPCell
        {
            BackgroundColor = LightBg,
            Padding = 10,
            BorderColor = BorderGray,
            BorderWidth = 1f
        };

        Paragraph pLabel = new Paragraph(label, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 8, TextMuted));
        Paragraph pValue = new Paragraph(value, FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, accentColor))
        {
            SpacingBefore = 2
        };

        cell.AddElement(pLabel);
        cell.AddElement(pValue);
        table.AddCell(cell);
    }

    private static PdfPCell CreateDataCell(string text, BaseColor bg, int alignment, bool bold = false)
    {
        Font font = bold 
            ? FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9, TextDark)
            : FontFactory.GetFont(FontFactory.HELVETICA, 9, TextDark);

        return new PdfPCell(new Phrase(text, font))
        {
            BackgroundColor = bg,
            HorizontalAlignment = alignment,
            Padding = 6,
            BorderColor = BorderGray,
            BorderWidth = 0.5f
        };
    }

    private class PdfHeaderFooterEvent : PdfPageEventHelper
    {
        public override void OnEndPage(PdfWriter writer, Document document)
        {
            PdfPTable footer = new PdfPTable(2) { TotalWidth = document.PageSize.Width - 72 };
            footer.SetWidths(new float[] { 1f, 1f });

            PdfPCell leftCell = new PdfPCell(new Phrase("CAD Quantity Automation · JSE", FontFactory.GetFont(FontFactory.HELVETICA, 8, TextMuted)))
            {
                Border = Rectangle.NO_BORDER,
                HorizontalAlignment = Element.ALIGN_LEFT
            };

            PdfPCell rightCell = new PdfPCell(new Phrase($"Page {writer.PageNumber}", FontFactory.GetFont(FontFactory.HELVETICA, 8, TextMuted)))
            {
                Border = Rectangle.NO_BORDER,
                HorizontalAlignment = Element.ALIGN_RIGHT
            };

            footer.AddCell(leftCell);
            footer.AddCell(rightCell);
            footer.WriteSelectedRows(0, -1, 36, 25, writer.DirectContent);
        }
    }
}
