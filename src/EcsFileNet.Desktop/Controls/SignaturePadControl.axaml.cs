using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using System;
using System.Collections.Generic;
using System.IO;

namespace EcsFileNet.Desktop.Controls;

public partial class SignaturePadControl : UserControl
{
    // Signature strokes (list of point lists)
    private readonly List<List<Point>> _strokes = new();
    private List<Point>? _currentStroke;
    private bool _isDrawing;

    // Drawing configuration
    private readonly Pen _signaturePen = new Pen(Brushes.Black, 2, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);

    // Events
    public event EventHandler? SignatureChanged;

    // Properties
    public static readonly StyledProperty<bool> HasSignatureProperty =
        AvaloniaProperty.Register<SignaturePadControl, bool>(nameof(HasSignature));

    public bool HasSignature
    {
        get => GetValue(HasSignatureProperty);
        private set => SetValue(HasSignatureProperty, value);
    }

    public SignaturePadControl()
    {
        InitializeComponent();

        // Wire up pointer events on canvas
        SignatureCanvas.PointerPressed += OnPointerPressed;
        SignatureCanvas.PointerMoved += OnPointerMoved;
        SignatureCanvas.PointerReleased += OnPointerReleased;
        SignatureCanvas.PointerCaptureLost += OnPointerCaptureLost;
    }

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.GetCurrentPoint(SignatureCanvas).Properties.IsLeftButtonPressed)
        {
            _isDrawing = true;
            _currentStroke = new List<Point> { e.GetPosition(SignatureCanvas) };
            _strokes.Add(_currentStroke);
            e.Pointer.Capture(SignatureCanvas);
        }
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_isDrawing && _currentStroke != null)
        {
            var point = e.GetPosition(SignatureCanvas);
            _currentStroke.Add(point);
            InvalidateVisual();
        }
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (_isDrawing)
        {
            _isDrawing = false;
            _currentStroke = null;
            e.Pointer.Capture(null);

            HasSignature = _strokes.Count > 0;
            SignatureChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    private void OnPointerCaptureLost(object? sender, PointerCaptureLostEventArgs e)
    {
        _isDrawing = false;
        _currentStroke = null;
    }

    private void OnClearClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Clear();
    }

    public void Clear()
    {
        _strokes.Clear();
        _currentStroke = null;
        _isDrawing = false;
        HasSignature = false;
        InvalidateVisual();
        SignatureChanged?.Invoke(this, EventArgs.Empty);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        // Draw all strokes
        foreach (var stroke in _strokes)
        {
            if (stroke.Count < 2) continue;

            var geometry = new StreamGeometry();
            using (var ctx = geometry.Open())
            {
                ctx.BeginFigure(stroke[0], false);
                for (int i = 1; i < stroke.Count; i++)
                {
                    ctx.LineTo(stroke[i]);
                }
            }
            context.DrawGeometry(null, _signaturePen, geometry);
        }
    }

    /// <summary>
    /// Export the signature as PNG bytes with transparent background.
    /// </summary>
    public byte[]? GetSignatureBytes()
    {
        if (_strokes.Count == 0)
            return null;

        // Calculate bounding box of all strokes
        double minX = double.MaxValue, minY = double.MaxValue;
        double maxX = double.MinValue, maxY = double.MinValue;

        foreach (var stroke in _strokes)
        {
            foreach (var point in stroke)
            {
                minX = Math.Min(minX, point.X);
                minY = Math.Min(minY, point.Y);
                maxX = Math.Max(maxX, point.X);
                maxY = Math.Max(maxY, point.Y);
            }
        }

        // Add padding
        const double padding = 10;
        minX = Math.Max(0, minX - padding);
        minY = Math.Max(0, minY - padding);
        maxX += padding;
        maxY += padding;

        int width = (int)Math.Ceiling(maxX - minX);
        int height = (int)Math.Ceiling(maxY - minY);

        if (width <= 0 || height <= 0)
            return null;

        // Create bitmap and render strokes
        var pixelSize = new PixelSize(width, height);
        var dpi = new Vector(96, 96);

        using var bitmap = new RenderTargetBitmap(pixelSize, dpi);
        using (var ctx = bitmap.CreateDrawingContext())
        {
            // Transparent background
            ctx.FillRectangle(Brushes.Transparent, new Rect(0, 0, width, height));

            // Translate strokes to start at origin
            foreach (var stroke in _strokes)
            {
                if (stroke.Count < 2) continue;

                var geometry = new StreamGeometry();
                using (var gctx = geometry.Open())
                {
                    gctx.BeginFigure(new Point(stroke[0].X - minX, stroke[0].Y - minY), false);
                    for (int i = 1; i < stroke.Count; i++)
                    {
                        gctx.LineTo(new Point(stroke[i].X - minX, stroke[i].Y - minY));
                    }
                }
                ctx.DrawGeometry(null, _signaturePen, geometry);
            }
        }

        // Export to PNG
        using var stream = new MemoryStream();
        bitmap.Save(stream);
        return stream.ToArray();
    }

    /// <summary>
    /// Load a signature from PNG bytes (for preview/edit).
    /// </summary>
    public void LoadSignature(byte[]? signatureBytes)
    {
        // This control captures new signatures - loading is for display only
        // A separate Image control should be used to display captured signatures
        Clear();
    }
}
