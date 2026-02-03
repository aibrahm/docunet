# Phase 12: Document Viewer - Research

**Researched:** 2026-02-02
**Domain:** PDF/TIFF/Image viewing in Avalonia UI with annotations and QR codes
**Confidence:** HIGH

<research_summary>
## Summary

Researched the Avalonia UI ecosystem for building an in-app document viewer with PDF, TIFF, and image support, annotation overlay capabilities, and QR code generation for printed documents.

**Key finding:** The project already uses PdfPig and ZXing.Net.Bindings.SkiaSharp, which form the foundation for this phase. PDF rendering requires a new library (PDFtoImage or PdfPig.Rendering.Skia), while TIFF/image viewing uses existing ImageSharp/Magick.NET capabilities. Annotations should be stored as database entities rather than embedded in PDFs to keep the implementation simple and avoid commercial PDF libraries.

**Primary recommendation:** Use PDFtoImage (PDFium-based) for PDF page rendering to SKBitmap, display pages via ItemsRepeater with VirtualizingStackPanel for performance, use Canvas overlay for annotations, and leverage existing ZXing.Net for QR code generation.
</research_summary>

<standard_stack>
## Standard Stack

The established libraries/tools for this domain:

### Core
| Library | Version | Purpose | Why Standard |
|---------|---------|---------|--------------|
| PDFtoImage | 5.2.0 | PDF to image rendering | Uses PDFium (Chrome's engine), cross-platform via SkiaSharp |
| SkiaSharp | 3.116.1 | 2D graphics rendering | Already used via ZXing.Net, native performance |
| ImageSharp | 3.1.6 | TIFF/image processing | Cross-platform, multi-page TIFF support, pure .NET |
| ZXing.Net.Bindings.SkiaSharp | 0.16.14 | QR code generation | **Already in project**, supports QR_CODE format |

### Supporting
| Library | Version | Purpose | When to Use |
|---------|---------|---------|-------------|
| PdfPig | 0.1.13 | PDF text extraction | **Already in project**, use for page count/metadata |
| Magick.NET | 14.10.1 | Image preprocessing | **Already in project**, fallback for complex TIFFs |

### Alternatives Considered
| Instead of | Could Use | Tradeoff |
|------------|-----------|----------|
| PDFtoImage | PdfPig.Rendering.Skia | PdfPig.Rendering.Skia uses same PdfPig we have but is alpha; PDFtoImage is more mature |
| PDFtoImage | AvaloniaPdfViewer (NuGet) | Pre-built control but pre-release (0.0.2-pre), less control over UX |
| ImageSharp | Magick.NET | Magick.NET already in project but has native dependencies; ImageSharp is pure .NET |

**Installation:**
```bash
dotnet add package PDFtoImage --version 5.2.0
dotnet add package SixLabors.ImageSharp --version 3.1.6
# ZXing.Net.Bindings.SkiaSharp already installed
# PdfPig already installed
```
</standard_stack>

<architecture_patterns>
## Architecture Patterns

### Recommended Project Structure
```
src/EcsFileNet.Desktop/
├── Views/
│   ├── DocumentViewerView.axaml       # Main viewer container
│   └── DocumentViewerView.axaml.cs
├── ViewModels/
│   └── DocumentViewerViewModel.cs     # Page navigation, zoom, annotations state
├── Controls/
│   ├── PageViewer.axaml               # Single page with annotation overlay
│   └── AnnotationCanvas.axaml         # Canvas for drawing/displaying annotations
├── Services/
│   ├── IDocumentRenderService.cs      # Abstraction for rendering docs to images
│   └── DocumentRenderService.cs       # PDFtoImage/ImageSharp implementation
└── Models/
    └── PageRenderResult.cs            # SKBitmap + metadata for a page

src/EcsFileNet.Shared/
└── Entities/
    └── DocumentAnnotation.cs          # Database entity for annotations
```

### Pattern 1: Lazy Page Rendering with Virtualization
**What:** Render PDF/TIFF pages to bitmaps on-demand as user scrolls, using VirtualizingStackPanel
**When to use:** Multi-page documents (PDFs, multi-page TIFFs)
**Example:**
```xml
<!-- DocumentViewerView.axaml -->
<ScrollViewer HorizontalScrollBarVisibility="Auto"
              VerticalScrollBarVisibility="Auto">
    <ItemsRepeater ItemsSource="{Binding Pages}">
        <ItemsRepeater.Layout>
            <StackLayout Orientation="Vertical" Spacing="10"/>
        </ItemsRepeater.Layout>
        <ItemsRepeater.ItemTemplate>
            <DataTemplate>
                <Grid>
                    <!-- Page image -->
                    <Image Source="{Binding RenderedBitmap}"
                           Width="{Binding Width}"
                           Height="{Binding Height}"/>
                    <!-- Annotation overlay -->
                    <Canvas Name="AnnotationLayer"
                            IsHitTestVisible="True"/>
                </Grid>
            </DataTemplate>
        </ItemsRepeater.ItemTemplate>
    </ItemsRepeater>
</ScrollViewer>
```

### Pattern 2: Annotation Entity Model
**What:** Store annotations as database entities linked to documents, not embedded in PDFs
**When to use:** All annotation scenarios (avoids complex PDF modification libraries)
**Example:**
```csharp
// DocumentAnnotation.cs
public class DocumentAnnotation
{
    public int Id { get; set; }
    public int DocumentId { get; set; }
    public int PageNumber { get; set; }
    public AnnotationType Type { get; set; } // Highlight, Note, Rectangle, etc.
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public string? Text { get; set; }        // For notes/comments
    public string? Color { get; set; }        // "#FFFF00" for highlight
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;

    public Document Document { get; set; } = null!;
}

public enum AnnotationType
{
    Highlight,
    Note,
    Rectangle,
    Underline,
    Strikethrough
}
```

### Pattern 3: QR Code Generation for Print
**What:** Generate QR code with document URL/barcode, overlay on rendered page for printing
**When to use:** Print documents with scannable link back to system
**Example:**
```csharp
// Using existing ZXing.Net.Bindings.SkiaSharp
using ZXing.SkiaSharp;
using ZXing.QrCode;

public SKBitmap GenerateQrCode(string documentUrl, int size = 150)
{
    var writer = new BarcodeWriter<SKBitmap>
    {
        Format = ZXing.BarcodeFormat.QR_CODE,
        Options = new QrCodeEncodingOptions
        {
            Width = size,
            Height = size,
            Margin = 1,
            CharacterSet = "UTF-8"
        }
    };
    return writer.Write(documentUrl);
}
```

### Pattern 4: Canvas-Based Annotation Overlay
**What:** Use Avalonia Canvas on top of page image for drawing/displaying annotations
**When to use:** Interactive annotation creation and display
**Example:**
```csharp
// Draw annotations on canvas
private void RenderAnnotations(Canvas canvas, IEnumerable<DocumentAnnotation> annotations)
{
    canvas.Children.Clear();

    foreach (var annotation in annotations)
    {
        switch (annotation.Type)
        {
            case AnnotationType.Highlight:
                var rect = new Rectangle
                {
                    Fill = new SolidColorBrush(Color.Parse(annotation.Color ?? "#FFFF00")),
                    Opacity = 0.4,
                    Width = annotation.Width,
                    Height = annotation.Height
                };
                Canvas.SetLeft(rect, annotation.X);
                Canvas.SetTop(rect, annotation.Y);
                canvas.Children.Add(rect);
                break;

            case AnnotationType.Note:
                // Show note icon, tooltip on hover
                var noteIcon = new Path { /* sticky note icon */ };
                Canvas.SetLeft(noteIcon, annotation.X);
                Canvas.SetTop(noteIcon, annotation.Y);
                ToolTip.SetTip(noteIcon, annotation.Text);
                canvas.Children.Add(noteIcon);
                break;
        }
    }
}
```

### Anti-Patterns to Avoid
- **Loading all pages at once:** Memory explosion with large PDFs. Use virtualization and lazy loading.
- **Embedding annotations in PDF:** Requires commercial PDF libraries with write support. Store in database instead.
- **Rendering pages on UI thread:** Blocks UI. Use async rendering with progress indication.
- **Not caching rendered pages:** Re-rendering on every scroll is expensive. Cache recent pages.
</architecture_patterns>

<dont_hand_roll>
## Don't Hand-Roll

Problems that look simple but have existing solutions:

| Problem | Don't Build | Use Instead | Why |
|---------|-------------|-------------|-----|
| PDF rendering | Custom PDF parser/renderer | PDFtoImage (PDFium) | PDFs are complex (fonts, transparency, gradients). PDFium is Chrome's battle-tested engine. |
| TIFF decoding | Manual TIFF format parsing | ImageSharp | Multi-page TIFFs have complex compression schemes (LZW, JPEG, CCITT). ImageSharp handles all. |
| QR code generation | Custom QR algorithm | ZXing.Net (already installed) | QR encoding has error correction levels, data encoding modes, mask patterns. ZXing handles it. |
| Image scaling/zoom | Manual pixel manipulation | SkiaSharp transforms | GPU-accelerated, handles interpolation, aspect ratio correctly. |
| Page virtualization | Custom scroll handling | VirtualizingStackPanel/ItemsRepeater | Avalonia's built-in virtualization handles container recycling, measure/arrange optimization. |

**Key insight:** Document rendering is a solved problem with mature libraries. PDFium (via PDFtoImage) is the same engine used in Chrome and Edge. Rolling custom PDF/TIFF rendering would take months and still have edge case bugs.
</dont_hand_roll>

<common_pitfalls>
## Common Pitfalls

### Pitfall 1: Memory Exhaustion with Large PDFs
**What goes wrong:** Loading 200-page PDF renders all pages, app crashes with OutOfMemoryException
**Why it happens:** Naive implementation loads all bitmaps into memory at once
**How to avoid:**
- Use virtualization (only render visible pages + small buffer)
- Dispose pages that scroll out of view
- Consider thumbnail vs full-resolution rendering
**Warning signs:** Memory usage grows linearly with page count; slow initial load

### Pitfall 2: PDFium Thread Safety
**What goes wrong:** Parallel page rendering causes access violations or corrupted output
**Why it happens:** PDFium native library is NOT thread-safe; all calls must be serialized
**How to avoid:**
- Render pages sequentially (PDFtoImage uses internal locks)
- For perceived performance, render visible pages first, then buffer pages async
- Don't try to parallelize PDF rendering
**Warning signs:** Intermittent crashes, corrupted images, "access violation" exceptions

### Pitfall 3: UI Thread Blocking During Render
**What goes wrong:** App freezes while rendering large PDF pages
**Why it happens:** PDF rendering is CPU-intensive; blocking UI thread
**How to avoid:**
- Render on background thread: `await Task.Run(() => PDFtoImage.Conversion.ToImage(...))`
- Show loading indicator per page
- Cancel ongoing renders when user navigates away
**Warning signs:** Spinning cursor, unresponsive scroll, frozen UI

### Pitfall 4: Annotation Coordinate Mismatch
**What goes wrong:** Annotations appear in wrong position after zoom or scroll
**Why it happens:** Mixing page coordinates (0-792 for letter size) with screen coordinates (pixels)
**How to avoid:**
- Store annotations in page coordinates (relative to 72 DPI page size)
- Apply zoom transform when displaying
- Use consistent coordinate system in all operations
**Warning signs:** Annotations drift with zoom level, wrong position on different monitors

### Pitfall 5: TIFF Compatibility Issues
**What goes wrong:** Some TIFFs fail to load or display incorrectly
**Why it happens:** TIFF is a container format with many compression schemes; not all libraries support all variants
**How to avoid:**
- Use ImageSharp as primary (broadest support)
- Fall back to Magick.NET for exotic TIFFs (already in project)
- Log failed formats for investigation
**Warning signs:** "Unsupported compression" errors, black/blank pages, wrong colors

### Pitfall 6: VirtualizingStackPanel Inside ScrollViewer Issues
**What goes wrong:** Virtualization breaks; all items render at once
**Why it happens:** Avalonia issue with certain ScrollViewer configurations or nested panels
**How to avoid:**
- Use ItemsRepeater instead of ItemsControl for best virtualization
- Set explicit Height on container or use DockPanel
- Avoid nested ScrollViewers
**Warning signs:** Memory grows with item count, initial load time scales linearly
</common_pitfalls>

<code_examples>
## Code Examples

Verified patterns from official sources:

### PDF Page Rendering with PDFtoImage
```csharp
// Source: https://github.com/sungaila/PDFtoImage
using PDFtoImage;
using SkiaSharp;

public async Task<SKBitmap> RenderPageAsync(Stream pdfStream, int pageNumber, int dpi = 150)
{
    return await Task.Run(() =>
    {
        // PDFtoImage uses 0-based page index
        var options = new RenderOptions(Dpi: dpi);
        return Conversion.ToImage(pdfStream, page: pageNumber - 1, options: options);
    });
}

public async IAsyncEnumerable<SKBitmap> RenderAllPagesAsync(Stream pdfStream, int dpi = 150)
{
    var options = new RenderOptions(Dpi: dpi);
    await foreach (var bitmap in Conversion.ToImagesAsync(pdfStream, options: options))
    {
        yield return bitmap;
    }
}
```

### Multi-Page TIFF with ImageSharp
```csharp
// Source: https://docs.sixlabors.com/
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Tiff;

public async Task<List<Image>> LoadTiffPagesAsync(string filePath)
{
    var pages = new List<Image>();

    using var image = await Image.LoadAsync(filePath);

    // ImageSharp treats multi-frame images (TIFF pages) as frames
    for (int i = 0; i < image.Frames.Count; i++)
    {
        var frame = image.Frames.CloneFrame(i);
        pages.Add(frame);
    }

    return pages;
}
```

### QR Code with Existing ZXing.Net
```csharp
// Source: https://github.com/micjahn/ZXing.Net - already installed in project
using ZXing.SkiaSharp;
using ZXing.QrCode;

public SKBitmap GenerateDocumentQrCode(int documentId, string baseUrl)
{
    var documentUrl = $"{baseUrl}/documents/{documentId}";

    var writer = new BarcodeWriter<SKBitmap>
    {
        Format = ZXing.BarcodeFormat.QR_CODE,
        Options = new QrCodeEncodingOptions
        {
            Width = 150,
            Height = 150,
            Margin = 1,
            ErrorCorrection = ZXing.QrCode.Internal.ErrorCorrectionLevel.M
        }
    };

    return writer.Write(documentUrl);
}
```

### Avalonia ItemsRepeater with Virtualization
```xml
<!-- Source: Avalonia Docs + Performance Tips -->
<ScrollViewer HorizontalScrollBarVisibility="Disabled"
              VerticalScrollBarVisibility="Auto">
    <ItemsRepeater ItemsSource="{Binding PageViewModels}"
                   Margin="20">
        <ItemsRepeater.Layout>
            <StackLayout Orientation="Vertical" Spacing="20"/>
        </ItemsRepeater.Layout>
        <ItemsRepeater.ItemTemplate>
            <DataTemplate DataType="{x:Type vm:PageViewModel}">
                <Border BorderBrush="Gray" BorderThickness="1"
                        Background="White" Padding="0">
                    <Grid>
                        <Image Source="{Binding PageBitmap}"
                               Stretch="Uniform"/>
                        <Canvas x:Name="AnnotationOverlay"
                                IsHitTestVisible="True"/>
                    </Grid>
                </Border>
            </DataTemplate>
        </ItemsRepeater.ItemTemplate>
    </ItemsRepeater>
</ScrollViewer>
```

### SKBitmap to Avalonia Bitmap Conversion
```csharp
// Convert SkiaSharp bitmap to Avalonia bitmap for display
using Avalonia.Media.Imaging;
using SkiaSharp;

public static Bitmap ToAvaloniaBitmap(this SKBitmap skBitmap)
{
    using var data = skBitmap.Encode(SKEncodedImageFormat.Png, 100);
    using var stream = data.AsStream();
    return new Bitmap(stream);
}
```
</code_examples>

<sota_updates>
## State of the Art (2025-2026)

What's changed recently:

| Old Approach | Current Approach | When Changed | Impact |
|--------------|------------------|--------------|--------|
| System.Drawing.Common for images | SkiaSharp/ImageSharp | .NET 6+ (2021) | System.Drawing not cross-platform; SkiaSharp/ImageSharp are standard |
| WPF PDF viewers | Avalonia-native with PDFium | 2023+ | Avalonia 11 matured; PDFtoImage provides cross-platform solution |
| QRCoder (System.Drawing) | ZXing.Net.Bindings.SkiaSharp | .NET 6+ | QRCoder's System.Drawing dependency breaks cross-platform; ZXing with SkiaSharp works everywhere |
| Full PDF library (iTextSharp) | Render-only (PDFtoImage) + database annotations | 2024+ | Commercial PDF libraries expensive; separating annotations to DB simpler and free |

**New tools/patterns to consider:**
- **PDFtoImage 5.x:** Added grayscale rendering, .NET 10 support
- **Avalonia 11.x:** Improved ItemsRepeater performance, better virtualization
- **SkiaSharp 3.x:** WebGPU support coming (not production-ready yet)

**Deprecated/outdated:**
- **PdfForge.Avalonia:** Linux-only (requires Poppler/Cairo). Not usable on Windows/macOS.
- **AvaloniaPdfViewer:** Still pre-release (0.0.2-pre), limited features, no text selection.
- **System.Drawing.Common:** Microsoft dropped cross-platform support in .NET 6+.
</sota_updates>

<open_questions>
## Open Questions

Things that couldn't be fully resolved:

1. **Exact DPI for rendering**
   - What we know: 150 DPI is standard for screen viewing; 300+ for print
   - What's unclear: User's preferred quality vs. performance tradeoff
   - Recommendation: Start with 150 DPI, add quality setting (Low/Medium/High)

2. **Annotation persistence format**
   - What we know: Database entity is simpler than PDF modification
   - What's unclear: Whether annotations should ever be exported back to PDF
   - Recommendation: Start with database-only; PDF export as future enhancement if needed

3. **Print with annotations and QR**
   - What we know: Can composite rendered page + annotations + QR into printable image
   - What's unclear: Best approach for multi-page print jobs on Windows
   - Recommendation: Generate composite images, use platform print dialog
</open_questions>

<sources>
## Sources

### Primary (HIGH confidence)
- [PDFtoImage GitHub](https://github.com/sungaila/PDFtoImage) - PDFium-based rendering, platform support, thread safety notes
- [ZXing.Net GitHub](https://github.com/micjahn/ZXing.Net) - QR code generation with SkiaSharp bindings
- [ImageSharp Docs](https://docs.sixlabors.com/) - TIFF namespace, multi-frame support
- [Avalonia Docs - VirtualizingStackPanel](https://docs.avaloniaui.net/docs/reference/controls/scrollviewer) - Virtualization patterns
- [Avalonia Performance Tips](https://avaloniaui.net/blog/10-avalonia-performance-tips-to-supercharge-your-app) - ItemsRepeater, CompiledBindings

### Secondary (MEDIUM confidence)
- [Avalonia Discussion #6194](https://github.com/AvaloniaUI/Avalonia/discussions/6194) - PDF viewer approaches, community patterns
- [ZXing.Net Discussion #493](https://github.com/micjahn/ZXing.Net/discussions/493) - QR generation with SkiaSharp examples

### Tertiary (LOW confidence - needs validation)
- AvaloniaPdfViewer (0.0.2-pre) - Not production-ready, but useful reference for patterns
</sources>

<metadata>
## Metadata

**Research scope:**
- Core technology: PDF/TIFF/Image rendering in Avalonia
- Ecosystem: PDFtoImage, ImageSharp, SkiaSharp, ZXing.Net
- Patterns: Lazy rendering, virtualization, canvas overlays, database annotations
- Pitfalls: Memory management, thread safety, coordinate systems

**Confidence breakdown:**
- Standard stack: HIGH - PDFtoImage well-documented, ZXing.Net already in project
- Architecture: HIGH - patterns from Avalonia docs and community proven
- Pitfalls: HIGH - documented in library READMEs and GitHub issues
- Code examples: HIGH - from official docs and verified examples

**Research date:** 2026-02-02
**Valid until:** 2026-03-02 (30 days - libraries stable)
</metadata>

---

*Phase: 12-document-viewer*
*Research completed: 2026-02-02*
*Ready for planning: yes*
