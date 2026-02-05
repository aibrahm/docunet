using System;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Typed HTTP client wrapper for API communication with JWT token management.
/// </summary>
public class ApiClient
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;
    private string? _authToken;

    public ApiClient(HttpClient httpClient, IOptions<ApiOptions> options)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri(options.Value.BaseUrl.TrimEnd('/') + "/");
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        };
    }

    /// <summary>
    /// Sets the JWT authentication token for subsequent requests.
    /// </summary>
    public void SetAuthToken(string token)
    {
        _authToken = token;
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);
    }

    /// <summary>
    /// Clears the JWT authentication token.
    /// </summary>
    public void ClearAuthToken()
    {
        _authToken = null;
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    /// <summary>
    /// Gets whether the client has an authentication token set.
    /// </summary>
    public bool IsAuthenticated => !string.IsNullOrEmpty(_authToken);

    /// <summary>
    /// Performs a GET request and deserializes the response.
    /// </summary>
    public async Task<T?> GetAsync<T>(string endpoint, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync(endpoint, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(_jsonOptions, ct);
    }

    /// <summary>
    /// Performs a POST request with a JSON body and deserializes the response.
    /// </summary>
    public async Task<T?> PostAsync<T>(string endpoint, object? body, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync(endpoint, body, _jsonOptions, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(_jsonOptions, ct);
    }

    /// <summary>
    /// Performs a POST request with a JSON body without expecting a response body.
    /// </summary>
    public async Task PostAsync(string endpoint, object? body, CancellationToken ct = default)
    {
        var response = await _httpClient.PostAsJsonAsync(endpoint, body, _jsonOptions, ct);
        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Performs a PUT request with a JSON body and deserializes the response.
    /// </summary>
    public async Task<T?> PutAsync<T>(string endpoint, object body, CancellationToken ct = default)
    {
        var response = await _httpClient.PutAsJsonAsync(endpoint, body, _jsonOptions, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(_jsonOptions, ct);
    }

    /// <summary>
    /// Performs a DELETE request.
    /// </summary>
    public async Task DeleteAsync(string endpoint, CancellationToken ct = default)
    {
        var response = await _httpClient.DeleteAsync(endpoint, ct);
        response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Performs a DELETE request and deserializes the response.
    /// </summary>
    public async Task<T?> DeleteWithResponseAsync<T>(string endpoint, CancellationToken ct = default)
    {
        var response = await _httpClient.DeleteAsync(endpoint, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(_jsonOptions, ct);
    }

    /// <summary>
    /// Performs a GET request and returns the response as a stream.
    /// </summary>
    public async Task<Stream> GetStreamAsync(string endpoint, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync(endpoint, HttpCompletionOption.ResponseHeadersRead, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStreamAsync(ct);
    }

    /// <summary>
    /// Performs a GET request and returns the response as byte array.
    /// </summary>
    public async Task<byte[]?> GetBytesAsync(string endpoint, CancellationToken ct = default)
    {
        var response = await _httpClient.GetAsync(endpoint, ct);
        if (!response.IsSuccessStatusCode)
            return null;
        return await response.Content.ReadAsByteArrayAsync(ct);
    }

    /// <summary>
    /// Performs a POST request with multipart form data (file upload).
    /// </summary>
    public async Task<T?> PostFileAsync<T>(string endpoint, Stream fileContent, string fileName,
        string? additionalField = null, string? additionalValue = null, CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent();
        using var streamContent = new StreamContent(fileContent);
        content.Add(streamContent, "file", fileName);

        if (additionalField != null && additionalValue != null)
        {
            content.Add(new StringContent(additionalValue), additionalField);
        }

        var response = await _httpClient.PostAsync(endpoint, content, ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(_jsonOptions, ct);
    }
}
