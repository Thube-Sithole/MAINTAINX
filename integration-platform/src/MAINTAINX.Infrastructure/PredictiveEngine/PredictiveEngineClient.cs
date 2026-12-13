
using System.Net.Http.Json;
using MAINTAINX.Application.Interfaces;

namespace MAINTAINX.Infrastructure.PredictiveEngine;

public class PredictiveEngineClient : IPredictiveEngineClient
{
    private readonly HttpClient _httpClient;

    public PredictiveEngineClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<bool> CheckHealthAsync(
        CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _httpClient.GetAsync(
                "health",
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var result = await response.Content.ReadFromJsonAsync<
                PredictiveEngineHealthResponse>(
                    cancellationToken: cancellationToken);

            return result?.Status == "healthy";
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    private sealed class PredictiveEngineHealthResponse
    {
        public string Status { get; set; } = string.Empty;

        public string Service { get; set; } = string.Empty;

        public string? Timestamp { get; set; }
    }
}
