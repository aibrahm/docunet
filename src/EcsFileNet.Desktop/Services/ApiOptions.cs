namespace EcsFileNet.Desktop.Services;

/// <summary>
/// Configuration options for API connection.
/// </summary>
public class ApiOptions
{
    /// <summary>
    /// Base URL for the API server.
    /// </summary>
    public string BaseUrl { get; set; } = "http://localhost:5000";
}
