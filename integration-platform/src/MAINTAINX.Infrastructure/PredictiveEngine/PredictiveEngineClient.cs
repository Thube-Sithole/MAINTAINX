
using System.Net.Http.Json;
using MAINTAINX.Application.Contracts.PredictiveEngine;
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

            var result = await response.Content
                .ReadFromJsonAsync<PredictiveEngineHealthResponse>(
                    cancellationToken: cancellationToken);

            return result?.Status == "healthy";
        }
        catch (HttpRequestException)
        {
            return false;
        }
    }

    public async Task<PredictiveEngineAssessmentResponse> RunAssessmentAsync(
        Guid equipmentId,
        CancellationToken cancellationToken = default)
    {
        if (equipmentId == Guid.Empty)
        {
            throw new ArgumentException(
                "Equipment ID cannot be empty.",
                nameof(equipmentId));
        }

        using var response = await _httpClient.PostAsync(
            $"equipment/{equipmentId}/assess",
            content: null,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        var assessment = await response.Content
            .ReadFromJsonAsync<PredictiveEngineAssessmentResponse>(
                cancellationToken: cancellationToken);

        return assessment ?? throw new InvalidOperationException(
            "The predictive engine returned an empty assessment response.");
    }

    private sealed class PredictiveEngineHealthResponse
    {
        public string Status { get; init; } = string.Empty;
    }
}
