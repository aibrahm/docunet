using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using EcsFileNet.Desktop.Configuration;
using ImageMagick;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// OCR service implementation using EasyOCR via Python subprocess.
/// </summary>
public class OcrService : IOcrService
{
    private readonly ILogger<OcrService> _logger;
    private readonly string _pythonPath;
    private readonly string _scriptPath;

    public OcrService(ILogger<OcrService> logger, IOptions<OcrSettings> options)
    {
        _logger = logger;

        // Resolve Python virtual environment path relative to application base directory
        var venvPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".venv"));
        _pythonPath = Path.Combine(venvPath, "bin", "python");
        _scriptPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "ocr_extract.py"));

        _logger.LogInformation("OcrService initialized. Python: {PythonPath}, Script: {ScriptPath}",
            _pythonPath, _scriptPath);
    }

    /// <inheritdoc />
    public bool IsConfigured()
    {
        if (!File.Exists(_pythonPath))
        {
            _logger.LogWarning("Python venv not found at: {PythonPath}. Run: python3 -m venv .venv && pip install easyocr", _pythonPath);
            return false;
        }

        if (!File.Exists(_scriptPath))
        {
            _logger.LogWarning("OCR script not found at: {ScriptPath}", _scriptPath);
            return false;
        }

        _logger.LogInformation("OCR configured. Python: {PythonPath}, Script: {ScriptPath}", _pythonPath, _scriptPath);
        return true;
    }

    /// <inheritdoc />
    public async Task<string> ExtractTextFromImageAsync(string imagePath, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured())
        {
            _logger.LogWarning("OCR not configured. Cannot extract text from image: {ImagePath}", imagePath);
            return string.Empty;
        }

        if (!File.Exists(imagePath))
        {
            _logger.LogWarning("Image file not found: {ImagePath}", imagePath);
            return string.Empty;
        }

        _logger.LogInformation("Starting OCR extraction for image: {ImagePath}", imagePath);

        try
        {
            var text = await RunEasyOcrAsync(imagePath, cancellationToken);

            _logger.LogInformation("OCR extraction completed. Image: {ImagePath}, Text length: {TextLength}",
                imagePath, text.Length);

            return text;
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("OCR extraction cancelled for image: {ImagePath}", imagePath);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during OCR extraction for image: {ImagePath}", imagePath);
            return string.Empty;
        }
    }

    /// <inheritdoc />
    public async Task<string> ExtractTextFromPdfAsync(string pdfPath, CancellationToken cancellationToken = default)
    {
        if (!IsConfigured())
        {
            _logger.LogWarning("OCR not configured. Cannot extract text from PDF: {PdfPath}", pdfPath);
            return string.Empty;
        }

        if (!File.Exists(pdfPath))
        {
            _logger.LogWarning("PDF file not found: {PdfPath}", pdfPath);
            return string.Empty;
        }

        _logger.LogInformation("Starting OCR extraction for PDF: {PdfPath}", pdfPath);

        var tempFiles = new List<string>();

        try
        {
            var textBuilder = new StringBuilder();

            // Read PDF pages as images using Magick.NET
            var settings = new MagickReadSettings
            {
                Density = new Density(300, 300)
            };

            using var images = new MagickImageCollection();
            await Task.Run(() => images.Read(pdfPath, settings), cancellationToken);

            _logger.LogInformation("PDF has {PageCount} pages", images.Count);

            for (int i = 0; i < images.Count; i++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var pageImage = images[i];
                var pageNumber = i + 1;

                var tempPagePath = Path.Combine(Path.GetTempPath(), $"ocr_pdf_page_{Guid.NewGuid()}.png");
                tempFiles.Add(tempPagePath);

                await Task.Run(() => pageImage.Write(tempPagePath), cancellationToken);

                var pageText = await ExtractTextFromImageAsync(tempPagePath, cancellationToken);

                if (!string.IsNullOrWhiteSpace(pageText))
                {
                    if (textBuilder.Length > 0)
                    {
                        textBuilder.AppendLine();
                        textBuilder.AppendLine($"--- Page {pageNumber} ---");
                        textBuilder.AppendLine();
                    }
                    textBuilder.Append(pageText);
                }

                _logger.LogDebug("Processed PDF page {PageNumber}/{TotalPages}", pageNumber, images.Count);
            }

            var fullText = textBuilder.ToString();

            _logger.LogInformation("OCR extraction completed for PDF: {PdfPath}, Text length: {TextLength}",
                pdfPath, fullText.Length);

            return fullText;
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("OCR extraction cancelled for PDF: {PdfPath}", pdfPath);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during OCR extraction for PDF: {PdfPath}", pdfPath);
            return string.Empty;
        }
        finally
        {
            foreach (var tempFile in tempFiles)
            {
                if (File.Exists(tempFile))
                {
                    try { File.Delete(tempFile); }
                    catch { }
                }
            }
        }
    }

    /// <summary>
    /// Runs EasyOCR via Python subprocess.
    /// </summary>
    private async Task<string> RunEasyOcrAsync(string imagePath, CancellationToken cancellationToken)
    {
        _logger.LogInformation("Running EasyOCR subprocess for: {ImagePath}", imagePath);

        var startInfo = new ProcessStartInfo
        {
            FileName = _pythonPath,
            Arguments = $"\"{_scriptPath}\" \"{imagePath}\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        try
        {
            using var process = new Process { StartInfo = startInfo };

            _logger.LogInformation("Starting: {Python} {Args}", _pythonPath, startInfo.Arguments);
            process.Start();

            var outputTask = process.StandardOutput.ReadToEndAsync();
            var errorTask = process.StandardError.ReadToEndAsync();

            await process.WaitForExitAsync(cancellationToken);

            var output = await outputTask;
            var error = await errorTask;

            if (process.ExitCode != 0)
            {
                _logger.LogError("EasyOCR exited with code {ExitCode}. Error: {Error}", process.ExitCode, error);
                return string.Empty;
            }

            _logger.LogInformation("EasyOCR returned text of length: {Length}", output.Trim().Length);
            return output.Trim();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "RunEasyOcrAsync failed");
            throw;
        }
    }
}
