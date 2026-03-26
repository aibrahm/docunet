using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Input;
using Avalonia.Media;
using EcsFileNet.Shared.DTOs;
using EcsFileNet.Shared.Models;

namespace EcsFileNet.Desktop.Controls;

/// <summary>
/// Custom control for displaying and drawing annotations on document pages.
/// </summary>
public partial class AnnotationCanvas : UserControl
{
    #region Styled Properties

    /// <summary>
    /// The collection of annotations to display.
    /// </summary>
    public static readonly StyledProperty<ObservableCollection<DocumentAnnotationDto>?> AnnotationsProperty =
        AvaloniaProperty.Register<AnnotationCanvas, ObservableCollection<DocumentAnnotationDto>?>(
            nameof(Annotations));

    /// <summary>
    /// The current annotation tool/type being used.
    /// </summary>
    public static readonly StyledProperty<AnnotationType> CurrentToolProperty =
        AvaloniaProperty.Register<AnnotationCanvas, AnnotationType>(
            nameof(CurrentTool), AnnotationType.Highlight);

    /// <summary>
    /// The current color for new annotations (hex format).
    /// </summary>
    public static readonly StyledProperty<string> CurrentColorProperty =
        AvaloniaProperty.Register<AnnotationCanvas, string>(
            nameof(CurrentColor), "#FFFF00");

    /// <summary>
    /// Scale factor for coordinate conversion (zoom level).
    /// </summary>
    public static readonly StyledProperty<double> ScaleProperty =
        AvaloniaProperty.Register<AnnotationCanvas, double>(
            nameof(Scale), 1.0);

    /// <summary>
    /// The page number this canvas is associated with.
    /// </summary>
    public static readonly StyledProperty<int> PageNumberProperty =
        AvaloniaProperty.Register<AnnotationCanvas, int>(
            nameof(PageNumber), 1);

    #endregion

    #region Properties

    public ObservableCollection<DocumentAnnotationDto>? Annotations
    {
        get => GetValue(AnnotationsProperty);
        set => SetValue(AnnotationsProperty, value);
    }

    public AnnotationType CurrentTool
    {
        get => GetValue(CurrentToolProperty);
        set => SetValue(CurrentToolProperty, value);
    }

    public string CurrentColor
    {
        get => GetValue(CurrentColorProperty);
        set => SetValue(CurrentColorProperty, value);
    }

    public double Scale
    {
        get => GetValue(ScaleProperty);
        set => SetValue(ScaleProperty, value);
    }

    public int PageNumber
    {
        get => GetValue(PageNumberProperty);
        set => SetValue(PageNumberProperty, value);
    }

    #endregion

    #region Events

    /// <summary>
    /// Raised when a new annotation is created by the user.
    /// </summary>
    public event EventHandler<DocumentAnnotationDto>? AnnotationCreated;

    /// <summary>
    /// Raised when an annotation is deleted by the user.
    /// </summary>
    public event EventHandler<Guid>? AnnotationDeleted;

    #endregion

    #region Private Fields

    private Canvas? _drawingCanvas;
    private bool _isDrawing;
    private Point _startPoint;
    private Rectangle? _previewShape;

    /// <summary>
    /// Base DPI for coordinate conversion (matches DocumentViewerViewModel.BaseDpi / default rendering).
    /// Since pages are rendered at BaseDpi * ZoomLevel, we need to account for zoom.
    /// </summary>
    private const int BaseDpi = 150;

    /// <summary>
    /// Standard page DPI for coordinate storage (72 DPI is PDF standard).
    /// </summary>
    private const int PageDpi = 72;

    #endregion

    public AnnotationCanvas()
    {
        InitializeComponent();
    }

    protected override void OnInitialized()
    {
        base.OnInitialized();
        _drawingCanvas = this.FindControl<Canvas>("DrawingCanvas");
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == AnnotationsProperty)
        {
            // Unsubscribe from old collection
            if (change.OldValue is ObservableCollection<DocumentAnnotationDto> oldCollection)
            {
                oldCollection.CollectionChanged -= OnAnnotationsCollectionChanged;
            }

            // Subscribe to new collection
            if (change.NewValue is ObservableCollection<DocumentAnnotationDto> newCollection)
            {
                newCollection.CollectionChanged += OnAnnotationsCollectionChanged;
            }

            RenderAnnotations();
        }
        else if (change.Property == ScaleProperty)
        {
            RenderAnnotations();
        }
    }

    private void OnAnnotationsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RenderAnnotations();
    }

    #region Rendering

    /// <summary>
    /// Clears and redraws all annotations on the canvas.
    /// </summary>
    public void RenderAnnotations()
    {
        if (_drawingCanvas == null)
            return;

        _drawingCanvas.Children.Clear();

        if (Annotations == null)
            return;

        foreach (var annotation in Annotations)
        {
            RenderAnnotation(annotation);
        }
    }

    /// <summary>
    /// Renders a single annotation to the canvas.
    /// </summary>
    private void RenderAnnotation(DocumentAnnotationDto annotation)
    {
        if (_drawingCanvas == null)
            return;

        // Convert page coordinates to screen coordinates
        var screenRect = PageToScreenCoordinates(annotation.X, annotation.Y, annotation.Width, annotation.Height);

        var brush = CreateBrush(annotation.Color, annotation.Opacity);
        var strokeBrush = CreateBrush(annotation.Color, 1.0);

        switch (annotation.Type)
        {
            case AnnotationType.Highlight:
                RenderHighlight(screenRect, brush, annotation.Id);
                break;

            case AnnotationType.Note:
                RenderNote(screenRect, strokeBrush, annotation.Text, annotation.Id);
                break;

            case AnnotationType.Rectangle:
                RenderRectangle(screenRect, strokeBrush, annotation.Id,
                    annotation.Opacity < 1.0 ? CreateBrush(annotation.Color, annotation.Opacity) : null);
                break;

            case AnnotationType.Underline:
                RenderUnderline(screenRect, strokeBrush, annotation.Id);
                break;

            case AnnotationType.Strikethrough:
                RenderStrikethrough(screenRect, strokeBrush, annotation.Id);
                break;
        }
    }

    private void RenderHighlight(Rect rect, IBrush brush, Guid annotationId)
    {
        var shape = new Rectangle
        {
            Width = rect.Width,
            Height = rect.Height,
            Fill = brush,
            Tag = annotationId
        };

        Canvas.SetLeft(shape, rect.X);
        Canvas.SetTop(shape, rect.Y);

        // Add context menu for deletion
        AddDeleteContextMenu(shape, annotationId);

        _drawingCanvas!.Children.Add(shape);
    }

    private void RenderNote(Rect rect, IBrush brush, string? text, Guid annotationId)
    {
        // Render note as a small icon/indicator
        var size = Math.Max(20 * Scale, 16);
        var icon = new Ellipse
        {
            Width = size,
            Height = size,
            Fill = brush,
            Stroke = Brushes.Black,
            StrokeThickness = 1,
            Tag = annotationId
        };

        Canvas.SetLeft(icon, rect.X);
        Canvas.SetTop(icon, rect.Y);

        // Show text on hover via tooltip
        if (!string.IsNullOrEmpty(text))
        {
            ToolTip.SetTip(icon, text);
        }

        AddDeleteContextMenu(icon, annotationId);

        _drawingCanvas!.Children.Add(icon);
    }

    private void RenderRectangle(Rect rect, IBrush strokeBrush, Guid annotationId, IBrush? fillBrush = null)
    {
        var shape = new Rectangle
        {
            Width = rect.Width,
            Height = rect.Height,
            Stroke = strokeBrush,
            StrokeThickness = 2,
            Fill = fillBrush,
            Tag = annotationId
        };

        Canvas.SetLeft(shape, rect.X);
        Canvas.SetTop(shape, rect.Y);

        AddDeleteContextMenu(shape, annotationId);

        _drawingCanvas!.Children.Add(shape);
    }

    private void RenderUnderline(Rect rect, IBrush brush, Guid annotationId)
    {
        var line = new Line
        {
            StartPoint = new Point(rect.X, rect.Y + rect.Height),
            EndPoint = new Point(rect.X + rect.Width, rect.Y + rect.Height),
            Stroke = brush,
            StrokeThickness = 2,
            Tag = annotationId
        };

        AddDeleteContextMenu(line, annotationId);

        _drawingCanvas!.Children.Add(line);
    }

    private void RenderStrikethrough(Rect rect, IBrush brush, Guid annotationId)
    {
        var line = new Line
        {
            StartPoint = new Point(rect.X, rect.Y + rect.Height / 2),
            EndPoint = new Point(rect.X + rect.Width, rect.Y + rect.Height / 2),
            Stroke = brush,
            StrokeThickness = 2,
            Tag = annotationId
        };

        AddDeleteContextMenu(line, annotationId);

        _drawingCanvas!.Children.Add(line);
    }

    private void AddDeleteContextMenu(Control element, Guid annotationId)
    {
        var contextMenu = new ContextMenu();
        var deleteItem = new MenuItem { Header = "Delete Annotation" };
        deleteItem.Click += (_, _) => AnnotationDeleted?.Invoke(this, annotationId);
        contextMenu.Items.Add(deleteItem);
        element.ContextMenu = contextMenu;
    }

    private static IBrush CreateBrush(string hexColor, double opacity)
    {
        try
        {
            var color = Color.Parse(hexColor);
            color = Color.FromArgb((byte)(opacity * 255), color.R, color.G, color.B);
            return new SolidColorBrush(color);
        }
        catch
        {
            return new SolidColorBrush(Color.FromArgb((byte)(opacity * 255), 255, 255, 0));
        }
    }

    #endregion

    #region Drawing Events

    private void OnPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (_drawingCanvas == null || e.GetCurrentPoint(this).Properties.IsRightButtonPressed)
            return;

        _isDrawing = true;
        _startPoint = e.GetPosition(_drawingCanvas);

        // Create preview shape
        _previewShape = new Rectangle
        {
            Stroke = CreateBrush(CurrentColor, 1.0),
            StrokeThickness = 1,
            StrokeDashArray = new Avalonia.Collections.AvaloniaList<double> { 4, 2 },
            Fill = CurrentTool == AnnotationType.Highlight
                ? CreateBrush(CurrentColor, 0.4)
                : null
        };

        Canvas.SetLeft(_previewShape, _startPoint.X);
        Canvas.SetTop(_previewShape, _startPoint.Y);
        _previewShape.Width = 0;
        _previewShape.Height = 0;

        _drawingCanvas.Children.Add(_previewShape);

        e.Handled = true;
    }

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (!_isDrawing || _previewShape == null || _drawingCanvas == null)
            return;

        var currentPoint = e.GetPosition(_drawingCanvas);

        // Calculate rectangle bounds
        var x = Math.Min(_startPoint.X, currentPoint.X);
        var y = Math.Min(_startPoint.Y, currentPoint.Y);
        var width = Math.Abs(currentPoint.X - _startPoint.X);
        var height = Math.Abs(currentPoint.Y - _startPoint.Y);

        Canvas.SetLeft(_previewShape, x);
        Canvas.SetTop(_previewShape, y);
        _previewShape.Width = width;
        _previewShape.Height = height;

        e.Handled = true;
    }

    private void OnPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (!_isDrawing || _previewShape == null || _drawingCanvas == null)
            return;

        _isDrawing = false;

        // Get final rectangle
        var x = Canvas.GetLeft(_previewShape);
        var y = Canvas.GetTop(_previewShape);
        var width = _previewShape.Width;
        var height = _previewShape.Height;

        // Remove preview
        _drawingCanvas.Children.Remove(_previewShape);
        _previewShape = null;

        // Only create annotation if it has some size
        if (width < 5 || height < 5)
            return;

        // Convert screen coordinates to page coordinates
        var pageCoords = ScreenToPageCoordinates(new Rect(x, y, width, height));

        // Create annotation DTO
        var annotation = new DocumentAnnotationDto
        {
            Id = Guid.NewGuid(),
            DocumentId = Guid.Empty, // Will be set by caller
            PageNumber = PageNumber,
            Type = CurrentTool,
            X = pageCoords.X,
            Y = pageCoords.Y,
            Width = pageCoords.Width,
            Height = pageCoords.Height,
            Color = CurrentColor,
            Opacity = CurrentTool == AnnotationType.Highlight ? 0.4 : 1.0,
            CreatedAt = DateTime.UtcNow
        };

        // Raise event for caller to save
        AnnotationCreated?.Invoke(this, annotation);

        e.Handled = true;
    }

    #endregion

    #region Coordinate Conversion

    /// <summary>
    /// Converts screen coordinates to page coordinates (72 DPI).
    /// </summary>
    private (double X, double Y, double Width, double Height) ScreenToPageCoordinates(Rect screenRect)
    {
        // Screen is at BaseDpi * Scale, need to convert to PageDpi (72)
        var effectiveDpi = BaseDpi * Scale;
        var conversionFactor = PageDpi / effectiveDpi;

        return (
            screenRect.X * conversionFactor,
            screenRect.Y * conversionFactor,
            screenRect.Width * conversionFactor,
            screenRect.Height * conversionFactor
        );
    }

    /// <summary>
    /// Converts page coordinates (72 DPI) to screen coordinates.
    /// </summary>
    private Rect PageToScreenCoordinates(double x, double y, double width, double height)
    {
        // Page is at PageDpi (72), screen is at BaseDpi * Scale
        var effectiveDpi = BaseDpi * Scale;
        var conversionFactor = effectiveDpi / PageDpi;

        return new Rect(
            x * conversionFactor,
            y * conversionFactor,
            width * conversionFactor,
            height * conversionFactor
        );
    }

    #endregion
}
