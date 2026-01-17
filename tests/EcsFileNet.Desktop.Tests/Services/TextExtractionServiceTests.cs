using EcsFileNet.Desktop.Services;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace EcsFileNet.Desktop.Tests.Services;

/// <summary>
/// Unit tests for TextExtractionService.
/// </summary>
public class TextExtractionServiceTests
{
    private readonly Mock<IOcrService> _mockOcrService;
    private readonly Mock<ILogger<TextExtractionService>> _mockLogger;
    private readonly TextExtractionService _service;

    public TextExtractionServiceTests()
    {
        _mockOcrService = new Mock<IOcrService>();
        _mockLogger = new Mock<ILogger<TextExtractionService>>();
        _service = new TextExtractionService(_mockOcrService.Object, _mockLogger.Object);
    }

    [Theory]
    [InlineData("document.pdf", true)]
    [InlineData("image.jpg", true)]
    [InlineData("image.jpeg", true)]
    [InlineData("image.png", true)]
    [InlineData("image.tif", true)]
    [InlineData("image.tiff", true)]
    [InlineData("image.bmp", true)]
    [InlineData("document.PDF", true)]
    [InlineData("document.Pdf", true)]
    [InlineData("document.doc", false)]
    [InlineData("document.docx", false)]
    [InlineData("spreadsheet.xlsx", false)]
    [InlineData("file.txt", false)]
    [InlineData("", false)]
    [InlineData("noextension", false)]
    public void IsSupported_ReturnsExpectedResult(string fileName, bool expected)
    {
        // Act
        var result = _service.IsSupported(fileName);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public async Task ExtractTextAsync_ReturnsEmptyString_WhenFilePathIsEmpty()
    {
        // Act
        var result = await _service.ExtractTextAsync("");

        // Assert
        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public async Task ExtractTextAsync_ReturnsEmptyString_WhenFilePathIsNull()
    {
        // Act
        var result = await _service.ExtractTextAsync(null!);

        // Assert
        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public async Task ExtractTextAsync_ReturnsEmptyString_WhenFileDoesNotExist()
    {
        // Arrange
        var nonExistentPath = "/path/to/nonexistent/file.pdf";

        // Act
        var result = await _service.ExtractTextAsync(nonExistentPath);

        // Assert
        Assert.Equal(string.Empty, result);
    }
}
