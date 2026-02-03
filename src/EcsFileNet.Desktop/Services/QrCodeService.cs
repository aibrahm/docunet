using System;
using System.IO;
using Avalonia.Media.Imaging;
using SkiaSharp;
using ZXing;
using ZXing.Common;
using ZXing.QrCode;
using ZXing.SkiaSharp;
using ZXing.SkiaSharp.Rendering;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Service for generating QR codes for documents.
/// Uses ZXing.Net with SkiaSharp for QR code generation.
/// </summary>
public class QrCodeService : IQrCodeService
{
    /// <inheritdoc />
    public Bitmap GenerateQrCode(string content, int size = 150)
    {
        if (string.IsNullOrEmpty(content))
            throw new ArgumentException("Content cannot be empty", nameof(content));

        var writer = new BarcodeWriter<SKBitmap>
        {
            Format = BarcodeFormat.QR_CODE,
            Options = new QrCodeEncodingOptions
            {
                Width = size,
                Height = size,
                Margin = 1,
                CharacterSet = "UTF-8",
                ErrorCorrection = ZXing.QrCode.Internal.ErrorCorrectionLevel.M
            },
            Renderer = new SKBitmapRenderer()
        };

        using var skBitmap = writer.Write(content);
        return SkBitmapToAvaloniaBitmap(skBitmap);
    }

    /// <inheritdoc />
    public Bitmap GeneratePrintableQrPage(
        Guid documentId,
        string referenceNumber,
        string barcode,
        string subject,
        string? baseUrl = null)
    {
        // Page dimensions (A5-ish, suitable for printing)
        const int pageWidth = 400;
        const int pageHeight = 500;
        const int qrSize = 200;
        const int margin = 20;

        // Generate the QR code content (URL if baseUrl provided, otherwise barcode)
        var qrContent = !string.IsNullOrEmpty(baseUrl)
            ? $"{baseUrl.TrimEnd('/')}/documents/{documentId}"
            : barcode;

        using var pageBitmap = new SKBitmap(pageWidth, pageHeight);
        using var canvas = new SKCanvas(pageBitmap);

        // White background
        canvas.Clear(SKColors.White);

        // Draw border
        using var borderPaint = new SKPaint
        {
            Color = SKColors.Black,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 2
        };
        canvas.DrawRect(margin, margin, pageWidth - 2 * margin, pageHeight - 2 * margin, borderPaint);

        // Generate QR code
        var qrWriter = new BarcodeWriter<SKBitmap>
        {
            Format = BarcodeFormat.QR_CODE,
            Options = new QrCodeEncodingOptions
            {
                Width = qrSize,
                Height = qrSize,
                Margin = 1,
                CharacterSet = "UTF-8",
                ErrorCorrection = ZXing.QrCode.Internal.ErrorCorrectionLevel.M
            },
            Renderer = new SKBitmapRenderer()
        };

        using var qrBitmap = qrWriter.Write(qrContent);

        // Draw QR code centered horizontally, near the top
        var qrX = (pageWidth - qrSize) / 2f;
        var qrY = margin + 30;
        canvas.DrawBitmap(qrBitmap, qrX, qrY);

        // Title paint
        using var titlePaint = new SKPaint
        {
            Color = SKColors.Black,
            TextSize = 18,
            IsAntialias = true,
            TextAlign = SKTextAlign.Center,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)
        };

        // Draw title "Document QR Code"
        canvas.DrawText("Document QR Code", pageWidth / 2f, margin + 20, titlePaint);

        // Label paint
        using var labelPaint = new SKPaint
        {
            Color = SKColors.DarkGray,
            TextSize = 12,
            IsAntialias = true,
            TextAlign = SKTextAlign.Left
        };

        // Value paint
        using var valuePaint = new SKPaint
        {
            Color = SKColors.Black,
            TextSize = 14,
            IsAntialias = true,
            TextAlign = SKTextAlign.Left,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyleWeight.SemiBold, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)
        };

        // Draw document info below QR code
        var infoY = qrY + qrSize + 30;
        var labelX = margin + 20;
        var valueX = margin + 120;

        // Reference Number
        canvas.DrawText("Reference:", labelX, infoY, labelPaint);
        canvas.DrawText(TruncateText(referenceNumber, 30), valueX, infoY, valuePaint);

        // Barcode
        infoY += 25;
        canvas.DrawText("Barcode:", labelX, infoY, labelPaint);
        canvas.DrawText(TruncateText(barcode, 30), valueX, infoY, valuePaint);

        // Subject
        infoY += 25;
        canvas.DrawText("Subject:", labelX, infoY, labelPaint);
        canvas.DrawText(TruncateText(subject, 35), valueX, infoY, valuePaint);

        // Second line of subject if too long
        if (subject.Length > 35)
        {
            infoY += 18;
            canvas.DrawText(TruncateText(subject.Substring(35), 35), valueX, infoY, valuePaint);
        }

        // Document ID
        infoY += 25;
        canvas.DrawText("Document ID:", labelX, infoY, labelPaint);
        using var smallPaint = new SKPaint
        {
            Color = SKColors.Gray,
            TextSize = 10,
            IsAntialias = true,
            TextAlign = SKTextAlign.Left
        };
        canvas.DrawText(documentId.ToString(), valueX, infoY, smallPaint);

        // Footer with scan instructions
        using var footerPaint = new SKPaint
        {
            Color = SKColors.Gray,
            TextSize = 11,
            IsAntialias = true,
            TextAlign = SKTextAlign.Center
        };
        canvas.DrawText("Scan QR code to access document in ECS FileNet", pageWidth / 2f, pageHeight - margin - 20, footerPaint);
        canvas.DrawText($"Generated: {DateTime.Now:yyyy-MM-dd HH:mm}", pageWidth / 2f, pageHeight - margin - 5, footerPaint);

        return SkBitmapToAvaloniaBitmap(pageBitmap);
    }

    /// <summary>
    /// Converts an SkiaSharp bitmap to an Avalonia bitmap.
    /// </summary>
    private static Bitmap SkBitmapToAvaloniaBitmap(SKBitmap skBitmap)
    {
        using var image = SKImage.FromBitmap(skBitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = data.AsStream();

        // Create a memory stream that we can seek on
        var memoryStream = new MemoryStream();
        stream.CopyTo(memoryStream);
        memoryStream.Position = 0;

        return new Bitmap(memoryStream);
    }

    /// <summary>
    /// Truncates text to a maximum length with ellipsis.
    /// </summary>
    private static string TruncateText(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;

        if (text.Length <= maxLength)
            return text;

        return text.Substring(0, maxLength - 3) + "...";
    }
}
