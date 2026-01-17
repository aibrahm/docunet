using EcsFileNet.Desktop.Data;
using EcsFileNet.Desktop.Models;
using EcsFileNet.Desktop.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace EcsFileNet.Desktop.Tests.Services;

/// <summary>
/// Unit tests for SearchService.
/// Uses in-memory database for testing (note: FTS-specific tests require SQL Server).
/// </summary>
public class SearchServiceTests : IDisposable
{
    private readonly EcsFileNetDbContext _dbContext;
    private readonly Mock<ILogger<SearchService>> _mockLogger;
    private readonly SearchService _service;

    public SearchServiceTests()
    {
        // Use in-memory database for unit tests
        var options = new DbContextOptionsBuilder<EcsFileNetDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _dbContext = new EcsFileNetDbContext(options);
        _mockLogger = new Mock<ILogger<SearchService>>();
        _service = new SearchService(_dbContext, _mockLogger.Object);

        // Seed test data
        SeedTestData();
    }

    private void SeedTestData()
    {
        var category = new Category
        {
            Id = 1,
            Name = "Test Category",
            IsActive = true
        };
        _dbContext.Categories.Add(category);

        var documents = new[]
        {
            new Document
            {
                Id = Guid.NewGuid(),
                ReferenceNumber = "001/ص",
                Subject = "Test Document One",
                Content = "This is the content of document one with some Arabic text: مرحبا",
                CategoryId = 1,
                Status = DocumentStatus.Draft,
                ReceivedDate = DateTime.UtcNow.AddDays(-2),
                CreatedAt = DateTime.UtcNow.AddDays(-2),
                UpdatedAt = DateTime.UtcNow.AddDays(-2),
                OcrStatus = OcrStatus.Completed
            },
            new Document
            {
                Id = Guid.NewGuid(),
                ReferenceNumber = "002/ص",
                Subject = "Another Document",
                Content = "Different content here with English text",
                CategoryId = 1,
                Status = DocumentStatus.Active,
                ReceivedDate = DateTime.UtcNow.AddDays(-1),
                CreatedAt = DateTime.UtcNow.AddDays(-1),
                UpdatedAt = DateTime.UtcNow.AddDays(-1),
                OcrStatus = OcrStatus.Completed
            },
            new Document
            {
                Id = Guid.NewGuid(),
                ReferenceNumber = "003/و",
                Subject = "Archived Document",
                Content = null,
                CategoryId = 1,
                Status = DocumentStatus.Archived,
                ReceivedDate = DateTime.UtcNow.AddDays(-5),
                CreatedAt = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-5),
                OcrStatus = OcrStatus.Pending
            }
        };

        _dbContext.Documents.AddRange(documents);
        _dbContext.SaveChanges();
    }

    [Fact]
    public async Task SearchAsync_ReturnsAllDocuments_WhenQueryEmpty()
    {
        // Act
        var results = await _service.SearchAsync(string.Empty);

        // Assert
        Assert.Equal(3, results.Count);
    }

    [Fact]
    public async Task SearchAsync_AppliesCategoryFilter()
    {
        // Arrange - Add a document in a different category
        var category2 = new Category { Id = 2, Name = "Other Category", IsActive = true };
        _dbContext.Categories.Add(category2);

        var doc = new Document
        {
            Id = Guid.NewGuid(),
            ReferenceNumber = "004/ص",
            Subject = "Different Category Document",
            CategoryId = 2,
            Status = DocumentStatus.Draft,
            ReceivedDate = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        _dbContext.Documents.Add(doc);
        await _dbContext.SaveChangesAsync();

        // Act - Filter by category 1
        var results = await _service.SearchAsync(string.Empty, categoryId: 1);

        // Assert
        Assert.Equal(3, results.Count);
        Assert.All(results, d => Assert.Equal(1, d.CategoryId));
    }

    [Fact]
    public async Task SearchAsync_AppliesStatusFilter()
    {
        // Act
        var results = await _service.SearchAsync(string.Empty, status: DocumentStatus.Active);

        // Assert
        Assert.Single(results);
        Assert.All(results, d => Assert.Equal(DocumentStatus.Active, d.Status));
    }

    [Fact]
    public async Task SearchAsync_AppliesBothFilters()
    {
        // Act
        var results = await _service.SearchAsync(
            string.Empty,
            categoryId: 1,
            status: DocumentStatus.Draft);

        // Assert
        Assert.Single(results);
        Assert.Equal(DocumentStatus.Draft, results[0].Status);
        Assert.Equal(1, results[0].CategoryId);
    }

    [Fact]
    public async Task SearchAsync_OrdersByReceivedDateDescending()
    {
        // Act
        var results = await _service.SearchAsync(string.Empty);

        // Assert
        Assert.Equal(3, results.Count);
        // Most recent first
        Assert.True(results[0].ReceivedDate >= results[1].ReceivedDate);
        Assert.True(results[1].ReceivedDate >= results[2].ReceivedDate);
    }

    [Fact]
    public async Task IsAvailableAsync_ReturnsFalse_WhenUsingInMemoryDatabase()
    {
        // In-memory database doesn't support FTS
        // This tests the fallback behavior

        // Act
        var isAvailable = await _service.IsAvailableAsync();

        // Assert
        Assert.False(isAvailable);
    }

    [Fact]
    public async Task SearchAsync_FallsBackToLike_WhenFtsNotAvailable()
    {
        // Arrange - In-memory database doesn't have FTS, so it will fallback
        // Act - Search for text that exists in Subject
        var results = await _service.SearchAsync("Test");

        // Assert - Should find document with "Test" in subject using LIKE fallback
        Assert.Single(results);
        Assert.Contains("Test", results[0].Subject);
    }

    [Fact]
    public async Task SearchAsync_FindsTextInContent_WithLikeFallback()
    {
        // Act - Search for text that exists in Content
        var results = await _service.SearchAsync("Arabic");

        // Assert
        Assert.Single(results);
        Assert.Contains("Arabic", results[0].Content);
    }

    [Fact]
    public async Task SearchAsync_ReturnsEmpty_WhenNoMatch()
    {
        // Act
        var results = await _service.SearchAsync("NonexistentText12345");

        // Assert
        Assert.Empty(results);
    }

    [Fact]
    public async Task SearchAsync_IncludesNavigationProperties()
    {
        // Act
        var results = await _service.SearchAsync(string.Empty);

        // Assert - Category should be loaded
        Assert.All(results, d => Assert.NotNull(d.Category));
    }

    public void Dispose()
    {
        _dbContext.Dispose();
    }
}

/// <summary>
/// Integration tests for SearchService that require SQL Server Full-Text Search.
/// These tests are skipped by default and should be run against a real database.
/// </summary>
[Trait("Category", "Integration")]
public class SearchServiceIntegrationTests
{
    // These tests would require a real SQL Server database with FTS configured
    // Mark as Skip for CI/unit test runs

    [Fact(Skip = "Requires SQL Server with Full-Text Search")]
    public async Task SearchAsync_FindsArabicText_WhenFtsConfigured()
    {
        // This test would verify Arabic text search works with FTS
        // Requires actual SQL Server database connection
        await Task.CompletedTask;
    }

    [Fact(Skip = "Requires SQL Server with Full-Text Search")]
    public async Task IsAvailableAsync_ReturnsTrue_WhenCatalogExists()
    {
        // This test would verify FTS catalog detection
        // Requires actual SQL Server database connection
        await Task.CompletedTask;
    }
}
