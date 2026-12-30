using System.Globalization;
using System.Text;
using System.Text.Json;
using GectorSale.Api.Data;
using GectorSale.Api.Domain;
using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;

namespace GectorSale.Api.Services;

/// <summary>
/// Формирует учебный PDF-счёт на лету из неизменяемого снимка счёта (Invoice.SnapshotJson).
/// Кириллица рисуется шрифтом Noto Sans, вшитым в PDF.
/// </summary>
public sealed class InvoicePdfService
{
    public const string FontFamily = "Noto Sans";

    private static readonly JsonSerializerOptions SnapshotJsonOptions = new(JsonSerializerDefaults.Web);
    private static readonly Lock FontInitLock = new();
    private static bool _fontResolverReady;

    private static readonly XColor InkColor = XColor.FromArgb(0xFF, 0x14, 0x21, 0x1C);
    private static readonly XColor MutedColor = XColor.FromArgb(0xFF, 0x5E, 0x6E, 0x66);
    private static readonly XColor BrandColor = XColor.FromArgb(0xFF, 0x12, 0x40, 0x36);
    private static readonly XColor LineColor = XColor.FromArgb(0xFF, 0xD9, 0xD6, 0xC9);
    private static readonly XColor WarnBgColor = XColor.FromArgb(0xFF, 0xFC, 0xF0, 0xDE);
    private static readonly XColor WarnInkColor = XColor.FromArgb(0xFF, 0x6B, 0x3D, 0x12);
    private static readonly XColor RowTintColor = XColor.FromArgb(0xFF, 0xF8, 0xF7, 0xF4);

    private static readonly XBrush InkBrush = new XSolidBrush(InkColor);
    private static readonly XBrush MutedBrush = new XSolidBrush(MutedColor);
    private static readonly XBrush BrandBrush = new XSolidBrush(BrandColor);
    private static readonly XBrush WhiteBrush = new XSolidBrush(XColors.White);
    private static readonly XBrush WarnBgBrush = new XSolidBrush(WarnBgColor);
    private static readonly XBrush WarnInkBrush = new XSolidBrush(WarnInkColor);
    private static readonly XBrush RowTintBrush = new XSolidBrush(RowTintColor);

    private const double Margin = 42;
    private const double PageWidth = 595.28;
    private const double PageHeight = 841.89;

    public InvoicePdfService()
    {
        EnsureFontResolver();
    }

    private static void EnsureFontResolver()
    {
        lock (FontInitLock)
        {
            if (_fontResolverReady)
            {
                return;
            }

            // PDFsharp 6.5+ требует явно выбрать условия лицензии; проект использует AGPL-3.0-only.
            PdfSharpLicense.SetAgplLicense();

            var fontsDir = Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts");
            var regularPath = Path.Combine(fontsDir, "NotoSans-Regular.ttf");
            var boldPath = Path.Combine(fontsDir, "NotoSans-Bold.ttf");

            if (!File.Exists(regularPath) || !File.Exists(boldPath))
            {
                throw new FileNotFoundException(
                    $"Invoice fonts not found in {fontsDir} (expected NotoSans-Regular.ttf and NotoSans-Bold.ttf).");
            }

            GlobalFontSettings.FontResolver = new NotoSansFontResolver(
                File.ReadAllBytes(regularPath), File.ReadAllBytes(boldPath));
            _fontResolverReady = true;
        }
    }

    public byte[] Generate(OrderEntity order, InvoiceEntity invoice)
    {
        var snapshot = JsonSerializer.Deserialize<InvoiceSnapshot>(invoice.SnapshotJson, SnapshotJsonOptions)
                       ?? throw new InvalidOperationException("Invoice snapshot is invalid.");

        using var document = new PdfDocument();
        document.Info.Title = $"Учебный счёт {invoice.Number} ({invoice.IncludedCount} позиций)";
        document.Info.Author = "Gector Sale — учебные материалы";
        document.Info.Subject = "Учебный документ. Не для реальных платежей.";
        document.Info.Creator = "Gector Sale API (ASP.NET Core + PDFsharp)";

        var page = document.AddPage();
        page.Size = PageSize.A4;
        var width = page.Width.Point;
        var height = page.Height.Point;
        var contentWidth = width - Margin * 2;

        using var gfx = XGraphics.FromPdfPage(page);

        var bold18 = new XFont(FontFamily, 18, XFontStyleEx.Bold);
        var bold13 = new XFont(FontFamily, 13, XFontStyleEx.Bold);
        var bold11 = new XFont(FontFamily, 11, XFontStyleEx.Bold);
        var bold10_5 = new XFont(FontFamily, 10.5, XFontStyleEx.Bold);
        var bold9 = new XFont(FontFamily, 9, XFontStyleEx.Bold);
        var bold8_4 = new XFont(FontFamily, 8.4, XFontStyleEx.Bold);
        var bold8_2 = new XFont(FontFamily, 8.2, XFontStyleEx.Bold);
        var bold8 = new XFont(FontFamily, 8, XFontStyleEx.Bold);
        var regular9_5 = new XFont(FontFamily, 9.5, XFontStyleEx.Regular);
        var regular9 = new XFont(FontFamily, 9, XFontStyleEx.Regular);
        var regular8_5 = new XFont(FontFamily, 8.5, XFontStyleEx.Regular);
        var regular8_4 = new XFont(FontFamily, 8.4, XFontStyleEx.Regular);
        var regular8 = new XFont(FontFamily, 8, XFontStyleEx.Regular);
        var regular7_5 = new XFont(FontFamily, 7.5, XFontStyleEx.Regular);

        var brandPen = new XPen(BrandColor, 1.2);
        var thinLinePen = new XPen(LineColor, 0.5);
        var totalLinePen = new XPen(BrandColor, 0.8);

        // Шапка
        DrawText(gfx, "УЧЕБНЫЙ СЧЁТ", Margin, 42, bold18, InkBrush);
        DrawText(gfx, $"{invoice.Number} / Заявка № {snapshot.OrderNumber}", Margin, 66, regular9_5, MutedBrush);
        DrawRight(gfx, "Gector Sale", width - Margin, 44, bold11, BrandBrush);
        DrawRight(gfx, "Учебный документ", width - Margin, 61, regular8_5, MutedBrush);
        gfx.DrawLine(brandPen, Margin, 80, width - Margin, 80);

        // Предупреждение
        gfx.DrawRectangle(WarnBgBrush, Margin, 92, contentWidth, 18);
        DrawText(gfx, "ВЫМЫШЛЕННЫЕ ДАННЫЕ. НЕ ДЛЯ РЕАЛЬНЫХ ПЛАТЕЖЕЙ.", Margin + 8, 96, bold8_2, WarnInkBrush);

        // Реквизиты
        var y = 126.0;
        DrawMixedLine(gfx, "Поставщик: ", "Gector Sale (вымышленная торговая компания).",
            Margin, y, bold9, regular9, InkBrush);
        y += 13;
        DrawMixedLine(gfx, "Плательщик: ", snapshot.Payer.Name,
            Margin, y, bold9, regular9, InkBrush);
        y += 13;
        DrawText(gfx,
            $"ИНН {snapshot.Payer.Inn} / КПП {snapshot.Payer.Kpp} · {snapshot.Payer.Address} · {snapshot.Payer.Email}",
            Margin, y, regular9, InkBrush);
        y += 13;
        DrawText(gfx, "Банковские реквизиты не указаны: документ учебный.", Margin, y, regular9, InkBrush);
        y += 13;

        // Таблица позиций
        var tableTop = y + 2;
        const double headerHeight = 22;
        gfx.DrawRectangle(BrandBrush, Margin, tableTop, contentWidth, headerHeight);

        var colNo = Margin + 6;
        const double colName = Margin + 28;
        const double nameWidth = 248;
        const double colQtyRight = 384;
        const double colPriceRight = 470;
        var colSumRight = width - Margin;

        var headerY = tableTop + 5.2;
        DrawText(gfx, "№", colNo, headerY, bold8, WhiteBrush);
        DrawText(gfx, "Товар поставщика", colName, headerY, bold8, WhiteBrush);
        DrawRight(gfx, "Кол-во", colQtyRight, headerY, bold8, WhiteBrush);
        DrawRight(gfx, "Цена, руб.", colPriceRight, headerY, bold8, WhiteBrush);
        DrawRight(gfx, "Сумма, руб.", colSumRight, headerY, bold8, WhiteBrush);

        var tableY = tableTop + headerHeight;
        const double lineHeight = 10.6;

        for (var index = 0; index < snapshot.Items.Count; index++)
        {
            var item = snapshot.Items[index];
            var nameLines = WrapText(gfx, item.SupplierName, regular8_4, nameWidth);
            var rowHeight = Math.Max(24, nameLines.Count * lineHeight + 10);

            if (index % 2 == 1)
            {
                gfx.DrawRectangle(RowTintBrush, Margin, tableY, contentWidth, rowHeight);
            }

            var firstLineY = tableY + 6.5;
            DrawText(gfx, item.LineNo.ToString(CultureInfo.InvariantCulture), colNo, firstLineY, regular8_4, MutedBrush);

            for (var lineIndex = 0; lineIndex < nameLines.Count; lineIndex++)
            {
                DrawText(gfx, nameLines[lineIndex], colName, firstLineY + lineIndex * lineHeight,
                    regular8_4, InkBrush);
            }

            DrawRight(gfx, $"{item.Quantity} {item.Unit}", colQtyRight, firstLineY, regular8_4, InkBrush);
            DrawRight(gfx, Money(item.UnitPriceKopecks), colPriceRight, firstLineY, regular8_4, InkBrush);
            DrawRight(gfx, Money(item.LineTotalKopecks), colSumRight, firstLineY, bold8_4, InkBrush);

            tableY += rowHeight;
            gfx.DrawLine(thinLinePen, Margin, tableY, width - Margin, tableY);
        }

        // Итог
        var summaryY = tableY + 18;
        gfx.DrawLine(totalLinePen, 330, summaryY - 3, width - Margin, summaryY - 3);
        DrawRight(gfx, "Итого к оплате:", 430, summaryY + 3, bold10_5, InkBrush);
        DrawRight(gfx, $"{Money(invoice.TotalKopecks)} руб.", colSumRight, summaryY + 1, bold13, BrandBrush);
        DrawRight(gfx, "Учебная сумма; отдельное начисление НДС не предусмотрено.",
            colSumRight, summaryY + 21, regular8, MutedBrush);

        // Примечания
        var notes = new List<string>
        {
            invoice.Scope == InvoiceScopes.Partial
                ? $"В счёт включены {invoice.IncludedCount} подобранных позиций. Остальные позиции ещё не подобраны и в счёт не входят."
                : $"В счёт включены все {invoice.IncludedCount} подобранных позиций. Сроки отгрузки по каждой позиции приведены в кабинете покупателя.",
        };
        if (invoice.Scope == InvoiceScopes.Full && invoice.IncludedCount == 10)
        {
            notes.Add("Позиция 10 подобрана в демо-режиме: данные носят учебный характер.");
        }
        notes.Add($"Статус оплаты: {(invoice.Paid ? "оплачено (учебно)" : "не оплачено")}.");

        var notesY = summaryY + 48;
        foreach (var note in notes)
        {
            foreach (var line in WrapText(gfx, note, regular8_5, contentWidth))
            {
                DrawText(gfx, line, Margin, notesY, regular8_5, MutedBrush);
                notesY += 11.5;
            }

            notesY += 3;
        }

        // Подвал
        gfx.DrawLine(thinLinePen, Margin, height - 54, width - Margin, height - 54);
        DrawText(gfx, "Учебный документ / Вымышленные реквизиты / Не для реальных платежей",
            Margin, height - 42, regular7_5, MutedBrush);
        DrawRight(gfx, "1", width - Margin, height - 42, regular7_5, MutedBrush);

        using var stream = new MemoryStream();
        document.Save(stream, closeStream: false);
        return stream.ToArray();
    }

    private static void DrawText(XGraphics gfx, string text, double x, double y, XFont font, XBrush brush)
    {
        gfx.DrawString(text, font, brush, new XRect(x, y, 1000, 40), XStringFormats.TopLeft);
    }

    private static void DrawRight(XGraphics gfx, string text, double rightX, double y, XFont font, XBrush brush)
    {
        gfx.DrawString(text, font, brush, new XRect(rightX - 1000, y, 1000, 40), XStringFormats.TopRight);
    }

    private static void DrawMixedLine(
        XGraphics gfx, string label, string value, double x, double y,
        XFont labelFont, XFont valueFont, XBrush brush)
    {
        DrawText(gfx, label, x, y, labelFont, brush);
        var labelWidth = gfx.MeasureString(label, labelFont).Width;
        DrawText(gfx, value, x + labelWidth, y, valueFont, brush);
    }

    private static List<string> WrapText(XGraphics gfx, string text, XFont font, double maxWidth)
    {
        var words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var lines = new List<string>();
        var current = new StringBuilder();

        foreach (var word in words)
        {
            var candidate = current.Length == 0 ? word : $"{current} {word}";
            if (gfx.MeasureString(candidate, font).Width <= maxWidth)
            {
                current.Clear().Append(candidate);
            }
            else
            {
                if (current.Length > 0)
                {
                    lines.Add(current.ToString());
                    current.Clear();
                }

                current.Append(word);
            }
        }

        if (current.Length > 0)
        {
            lines.Add(current.ToString());
        }

        return lines.Count > 0 ? lines : [string.Empty];
    }

    public static string Money(long kopecks)
    {
        var rubles = kopecks / 100m;
        var formatted = rubles.ToString("N2", CultureInfo.InvariantCulture);
        var parts = formatted.Split('.');
        var integerPart = parts[0].Replace(',', ' ');
        return $"{integerPart},{parts[1]}";
    }
}

public sealed class NotoSansFontResolver(byte[] regular, byte[] bold) : IFontResolver
{
    public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
    {
        var isNoto = familyName.Equals(InvoicePdfService.FontFamily, StringComparison.OrdinalIgnoreCase) ||
                     familyName.Equals("NotoSans", StringComparison.OrdinalIgnoreCase);
        if (!isNoto)
        {
            return new FontResolverInfo("NotoSans#Regular");
        }

        return new FontResolverInfo(isBold ? "NotoSans#Bold" : "NotoSans#Regular");
    }

    public byte[] GetFont(string faceName) =>
        faceName == "NotoSans#Bold" ? bold : regular;
}
