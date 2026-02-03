using SkiaSharp;
using ZXing;
using ZXing.Common;
using ZXing.SkiaSharp;
using ZXing.SkiaSharp.Rendering;

namespace EcsFileNet.Server.Services;

public class BarcodeService : IBarcodeService
{
    public byte[] GenerateBarcode(string content, int width = 300, int height = 100, bool includeText = true)
    {
        var writer = new BarcodeWriter<SKBitmap>
        {
            Format = BarcodeFormat.CODE_128,
            Options = new EncodingOptions
            {
                Width = width,
                Height = includeText ? height - 20 : height, // Reserve space for text
                Margin = 10,
                PureBarcode = !includeText
            },
            Renderer = new SKBitmapRenderer()
        };

        using var barcodeBitmap = writer.Write(content);

        if (includeText)
        {
            // Create larger bitmap with text
            using var finalBitmap = new SKBitmap(width, height);
            using var canvas = new SKCanvas(finalBitmap);

            canvas.Clear(SKColors.White);
            canvas.DrawBitmap(barcodeBitmap, 0, 0);

            // Draw text below barcode
            using var paint = new SKPaint
            {
                Color = SKColors.Black,
                TextSize = 14,
                IsAntialias = true,
                TextAlign = SKTextAlign.Center
            };
            canvas.DrawText(content, width / 2f, height - 5, paint);

            return BitmapToPng(finalBitmap);
        }

        return BitmapToPng(barcodeBitmap);
    }

    public byte[] GenerateBarcodeLabel(string content, string? documentSubject = null)
    {
        // Label size: 400x150 pixels (suitable for standard label printers)
        const int labelWidth = 400;
        const int labelHeight = 150;
        const int barcodeHeight = 80;

        var writer = new BarcodeWriter<SKBitmap>
        {
            Format = BarcodeFormat.CODE_128,
            Options = new EncodingOptions
            {
                Width = labelWidth - 40, // Margins
                Height = barcodeHeight,
                Margin = 0,
                PureBarcode = true
            },
            Renderer = new SKBitmapRenderer()
        };

        using var barcodeBitmap = writer.Write(content);
        using var labelBitmap = new SKBitmap(labelWidth, labelHeight);
        using var canvas = new SKCanvas(labelBitmap);

        canvas.Clear(SKColors.White);

        // Draw barcode centered
        var barcodeX = (labelWidth - barcodeBitmap.Width) / 2f;
        canvas.DrawBitmap(barcodeBitmap, barcodeX, 20);

        // Draw barcode text
        using var textPaint = new SKPaint
        {
            Color = SKColors.Black,
            TextSize = 16,
            IsAntialias = true,
            TextAlign = SKTextAlign.Center,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)
        };
        canvas.DrawText(content, labelWidth / 2f, barcodeHeight + 40, textPaint);

        // Draw document subject if provided (truncated)
        if (!string.IsNullOrEmpty(documentSubject))
        {
            using var subjectPaint = new SKPaint
            {
                Color = SKColors.DarkGray,
                TextSize = 12,
                IsAntialias = true,
                TextAlign = SKTextAlign.Center
            };

            var truncatedSubject = documentSubject.Length > 50
                ? documentSubject.Substring(0, 47) + "..."
                : documentSubject;
            canvas.DrawText(truncatedSubject, labelWidth / 2f, labelHeight - 10, subjectPaint);
        }

        return BitmapToPng(labelBitmap);
    }

    public string? ReadBarcode(byte[] imageData)
    {
        using var stream = new MemoryStream(imageData);
        using var bitmap = SKBitmap.Decode(stream);

        if (bitmap == null)
            return null;

        var luminanceSource = new SKBitmapLuminanceSource(bitmap);
        var reader = new BarcodeReader
        {
            AutoRotate = true,
            Options = new DecodingOptions
            {
                TryHarder = true,
                PossibleFormats = new[] { BarcodeFormat.CODE_128 }
            }
        };

        var result = reader.Decode(luminanceSource);
        return result?.Text;
    }

    private static byte[] BitmapToPng(SKBitmap bitmap)
    {
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }
}
