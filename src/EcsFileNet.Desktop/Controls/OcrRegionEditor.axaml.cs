using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using EcsFileNet.Desktop.ViewModels;
using EcsFileNet.Shared.DTOs;

namespace EcsFileNet.Desktop.Controls;

public partial class OcrRegionEditor : UserControl
{
    public OcrRegionEditor()
    {
        InitializeComponent();
    }

    protected override void OnLoaded(RoutedEventArgs e)
    {
        base.OnLoaded(e);
        WireCanvas();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        WireCanvas();
    }

    private bool _wired;

    private void WireCanvas()
    {
        if (_wired) return;

        var canvas = this.FindControl<AnnotationCanvas>("OcrAnnotationCanvas");
        if (canvas == null) return;

        canvas.AnnotationCreated += OnAnnotationCreated;
        canvas.AnnotationDeleted += OnAnnotationDeleted;
        _wired = true;
    }

    private void OnAnnotationCreated(object? sender, DocumentAnnotationDto annotation)
    {
        if (DataContext is OcrRegionEditorViewModel vm)
            vm.OnAnnotationCreated(annotation);
    }

    private void OnAnnotationDeleted(object? sender, System.Guid annotationId)
    {
        if (DataContext is OcrRegionEditorViewModel vm)
            vm.OnAnnotationDeleted(annotationId);
    }
}
