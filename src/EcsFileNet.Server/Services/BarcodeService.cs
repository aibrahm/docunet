using SkiaSharp;
using ZXing;
using ZXing.Common;
using ZXing.SkiaSharp;
using ZXing.SkiaSharp.Rendering;

namespace EcsFileNet.Server.Services;

/// <summary>
/// Generates Code 128 barcode images using ZXing.Net + SkiaSharp.
/// </summary>
public class BarcodeService : IBarcodeService
{
    /// <inheritdoc />
    public byte[] GenerateBarcode(string barcodeText, int width = 300, int height = 100)
    {
        var writer = new BarcodeWriter<SKBitmap>
        {
            Format = BarcodeFormat.CODE_128,
            Options = new EncodingOptions
            {
                Width = width,
                Height = height,
                PureBarcode = false, // Include text below barcode
                Margin = 10
            },
            Renderer = new SKBitmapRenderer()
        };

        using var bitmap = writer.Write(barcodeText);
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);

        return data.ToArray();
    }
}
