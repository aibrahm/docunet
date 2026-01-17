using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using EcsFileNet.Desktop.Models;
using EcsFileNet.Desktop.Services;

namespace EcsFileNet.Desktop.ViewModels;

public partial class DocumentDetailViewModel : ViewModelBase
{
    private readonly IDocumentService _documentService;

    public DocumentDetailViewModel()
    {
        _documentService = ServiceLocator.GetService<IDocumentService>();
    }

    [ObservableProperty]
    private Document? _document;

    [ObservableProperty]
    private ObservableCollection<DocumentVersion> _versions = new();

    [ObservableProperty]
    private ObservableCollection<Attachment> _attachments = new();

    [ObservableProperty]
    private bool _isLoading;

    public async Task LoadDocumentAsync(Guid documentId)
    {
        IsLoading = true;
        try
        {
            Document = await _documentService.GetByIdAsync(documentId);
            if (Document != null)
            {
                Versions = new ObservableCollection<DocumentVersion>(
                    Document.Versions.OrderByDescending(v => v.VersionNumber));
                Attachments = new ObservableCollection<Attachment>(Document.Attachments);
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    public void Clear()
    {
        Document = null;
        Versions.Clear();
        Attachments.Clear();
    }
}
