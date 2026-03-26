using SkiaSharp;
using ZXing;
using ZXing.Common;
using ZXing.SkiaSharp;
using ZXing.SkiaSharp.Rendering;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Generates high-resolution barcode label images using SkiaSharp and ZXing.
/// </summary>
public class BarcodeService : IBarcodeService
{
    private const int CanvasWidth = 1200;
    private const int CanvasHeight = 400;
    private const int PaddingSide = 30;
    private const int PaddingBetween = 20;
    private const int BorderWidth = 2;

    /// <inheritdoc />
    public byte[] GenerateLabel(string barcodeText, string referenceNumber, string date)
    {
        using var surface = SKSurface.Create(new SKImageInfo(CanvasWidth, CanvasHeight));
        var canvas = surface.Canvas;

        // White background
        canvas.Clear(SKColors.White);

        // Black border (2px)
        using var borderPaint = new SKPaint
        {
            Color = SKColors.Black,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = BorderWidth,
            IsAntialias = true
        };
        canvas.DrawRect(BorderWidth / 2f, BorderWidth / 2f,
            CanvasWidth - BorderWidth, CanvasHeight - BorderWidth, borderPaint);

        float y = PaddingBetween;

        // ── Header: "EGYPTIAN COMMERCIAL SERVICE" — bold, 24px, centered ──
        using var headerPaint = new SKPaint
        {
            Color = SKColors.Black,
            TextSize = 24,
            IsAntialias = true,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright),
            TextAlign = SKTextAlign.Center
        };
        y += 24; // text baseline
        canvas.DrawText("EGYPTIAN COMMERCIAL SERVICE", CanvasWidth / 2f, y, headerPaint);
        y += PaddingBetween;

        // ── Code 128 barcode — 1100px wide, 160px tall ──
        var barcodeWidth = CanvasWidth - (PaddingSide * 2); // 1140px
        var barcodeHeight = 160;

        var writer = new BarcodeWriter<SKBitmap>
        {
            Format = BarcodeFormat.CODE_128,
            Options = new EncodingOptions
            {
                Width = barcodeWidth,
                Height = barcodeHeight,
                PureBarcode = true,
                Margin = 0
            },
            Renderer = new SKBitmapRenderer()
        };

        using var barcodeBitmap = writer.Write(barcodeText);
        canvas.DrawBitmap(barcodeBitmap, PaddingSide, y);
        y += barcodeHeight + PaddingBetween;

        // ── Barcode text — monospace bold, 22px, centered ──
        using var barcodeTextPaint = new SKPaint
        {
            Color = SKColors.Black,
            TextSize = 22,
            IsAntialias = true,
            Typeface = SKTypeface.FromFamilyName("Courier New", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright),
            TextAlign = SKTextAlign.Center
        };
        y += 22;
        canvas.DrawText(barcodeText, CanvasWidth / 2f, y, barcodeTextPaint);
        y += PaddingBetween;

        // ── Left: "Ref: ..." — 16px  |  Right: "Date: ..." — 16px ──
        using var refPaint = new SKPaint
        {
            Color = SKColors.Black,
            TextSize = 16,
            IsAntialias = true,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright),
            TextAlign = SKTextAlign.Left
        };
        using var datePaint = new SKPaint
        {
            Color = SKColors.Black,
            TextSize = 16,
            IsAntialias = true,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright),
            TextAlign = SKTextAlign.Right
        };
        y += 16;
        canvas.DrawText($"Ref: {referenceNumber}", PaddingSide, y, refPaint);
        canvas.DrawText($"Date: {date}", CanvasWidth - PaddingSide, y, datePaint);
        y += PaddingBetween;

        // ── Footer: "REGISTERED CORRESPONDENCE" — 14px, gray, centered ──
        using var footerPaint = new SKPaint
        {
            Color = new SKColor(128, 128, 128),
            TextSize = 14,
            IsAntialias = true,
            Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyleWeight.Normal, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright),
            TextAlign = SKTextAlign.Center
        };
        y += 14;
        canvas.DrawText("REGISTERED CORRESPONDENCE", CanvasWidth / 2f, y, footerPaint);

        // Encode as PNG
        using var image = surface.Snapshot();
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        return data.ToArray();
    }
}
