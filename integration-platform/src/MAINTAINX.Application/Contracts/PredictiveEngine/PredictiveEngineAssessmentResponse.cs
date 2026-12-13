
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MAINTAINX.Application.Contracts.PredictiveEngine;

public sealed class PredictiveEngineAssessmentResponse
{
    [JsonPropertyName("id")]
    public Guid Id { get; init; }

    [JsonPropertyName("equipment_id")]
    public Guid EquipmentId { get; init; }

    [JsonPropertyName("component_id")]
    public Guid ComponentId { get; init; }

    [JsonPropertyName("assessment_type")]
    public string AssessmentType { get; init; } = string.Empty;

    [JsonPropertyName("overall_condition")]
    public string OverallCondition { get; init; } = string.Empty;

    [JsonPropertyName("finding_count")]
    public int FindingCount { get; init; }

    [JsonPropertyName("findings")]
    public List<PredictiveEngineFindingResponse> Findings { get; init; } = [];

    [JsonPropertyName("recommendation")]
    public string Recommendation { get; init; } = string.Empty;

    [JsonPropertyName("assessment_metadata")]
    public JsonElement AssessmentMetadata { get; init; }

    [JsonPropertyName("assessed_at")]
    public DateTimeOffset AssessedAt { get; init; }
}
