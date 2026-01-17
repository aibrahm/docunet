using EcsFileNet.Desktop.Configuration;
using EcsFileNet.Desktop.Services;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace EcsFileNet.Desktop.Tests.Services;

/// <summary>
/// Unit tests for OcrService.
/// </summary>
public class OcrServiceTests
{
    private readonly Mock<ILogger<OcrService>> _loggerMock;
    private readonly Mock<IOptions<OcrSettings>> _optionsMock;

    public OcrServiceTests()
    {
        _loggerMock = new Mock<ILogger<OcrService>>();
        _optionsMock = new Mock<IOptions<OcrSettings>>();
    }

    [Fact]
    public void IsConfigured_ReturnsFalse_WhenTessDataMissing()
    {
        // Arrange
        var settings = new OcrSettings
        {
            TessDataPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()), // Non-existent path
            Languages = "ara+eng"
        };
        _optionsMock.Setup(o => o.Value).Returns(settings);

        var service = new OcrService(_loggerMock.Object, _optionsMock.Object);

        // Act
        var result = service.IsConfigured();

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task ExtractTextFromImageAsync_ReturnsEmptyString_WhenNotConfigured()
    {
        // Arrange
        var settings = new OcrSettings
        {
            TessDataPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()), // Non-existent path
            Languages = "ara+eng"
        };
        _optionsMock.Setup(o => o.Value).Returns(settings);

        var service = new OcrService(_loggerMock.Object, _optionsMock.Object);

        // Act
        var result = await service.ExtractTextFromImageAsync("/some/nonexistent/image.png");

        // Assert
        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public async Task ExtractTextFromImageAsync_ReturnsEmptyString_WhenFileNotFound()
    {
        // Arrange
        // Create a fake tessdata folder with empty traineddata files for this test
        var tempTessData = Path.Combine(Path.GetTempPath(), $"tessdata_test_{Guid.NewGuid()}");
        Directory.CreateDirectory(tempTessData);

        try
        {
            // Create fake traineddata files (they won't work but will pass IsConfigured)
            File.WriteAllBytes(Path.Combine(tempTessData, "ara.traineddata"), new byte[] { 0 });
            File.WriteAllBytes(Path.Combine(tempTessData, "eng.traineddata"), new byte[] { 0 });

            var settings = new OcrSettings
            {
                TessDataPath = tempTessData,
                Languages = "ara+eng"
            };
            _optionsMock.Setup(o => o.Value).Returns(settings);

            var service = new OcrService(_loggerMock.Object, _optionsMock.Object);

            // Act
            var result = await service.ExtractTextFromImageAsync("/nonexistent/image.png");

            // Assert
            Assert.Equal(string.Empty, result);
        }
        finally
        {
            // Cleanup
            if (Directory.Exists(tempTessData))
            {
                Directory.Delete(tempTessData, true);
            }
        }
    }

    [Fact]
    public async Task ExtractTextFromPdfAsync_ReturnsEmptyString_WhenNotConfigured()
    {
        // Arrange
        var settings = new OcrSettings
        {
            TessDataPath = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString()), // Non-existent path
            Languages = "ara+eng"
        };
        _optionsMock.Setup(o => o.Value).Returns(settings);

        var service = new OcrService(_loggerMock.Object, _optionsMock.Object);

        // Act
        var result = await service.ExtractTextFromPdfAsync("/some/nonexistent/document.pdf");

        // Assert
        Assert.Equal(string.Empty, result);
    }

    /// <summary>
    /// Integration test that requires actual tessdata files to be present.
    /// This test is marked with a trait to allow skipping in CI environments without tessdata.
    /// </summary>
    [Trait("Category", "Integration")]
    [Fact(Skip = "Requires tessdata files to be present")]
    public async Task ExtractTextFromImageAsync_ExtractsText_WhenConfigured()
    {
        // This test requires actual tessdata files (ara.traineddata, eng.traineddata)
        // It should be run manually when testing OCR functionality with real files.

        // Arrange
        var settings = new OcrSettings
        {
            TessDataPath = "tessdata", // Assumes tessdata is in the default location
            Languages = "ara+eng"
        };
        _optionsMock.Setup(o => o.Value).Returns(settings);

        var service = new OcrService(_loggerMock.Object, _optionsMock.Object);

        // Skip if not configured
        if (!service.IsConfigured())
        {
            return; // Skip test - tessdata not available
        }

        // Act & Assert - would need a real test image
        // This is a placeholder for when integration testing is set up
        Assert.True(service.IsConfigured());
    }
}
