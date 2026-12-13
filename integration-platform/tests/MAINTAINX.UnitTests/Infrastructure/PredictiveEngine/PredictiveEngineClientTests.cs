
using System.Net;
using System.Text;
using MAINTAINX.Infrastructure.PredictiveEngine;

namespace MAINTAINX.UnitTests.Infrastructure.PredictiveEngine;

public sealed class PredictiveEngineClientTests
{
    [Fact]
    public async Task RunAssessmentAsync_ValidResponse_DeserializesAssessmentCorrectly()
    {
        // Arrange
        var equipmentId = Guid.NewGuid();
        var componentId = Guid.NewGuid();
        var assessmentId = Guid.NewGuid();

        var json = $$"""
        {
            "id": "{{assessmentId}}",
            "equipment_id": "{{equipmentId}}",
            "component_id": "{{componentId}}",
            "assessment_type": "condition_assessment",
            "overall_condition": "warning",
            "finding_count": 1,
            "findings": [
                {
                    "sensor": "vibration_rms",
                    "severity": "warning",
                    "value": 7.5,
                    "unit": "mm/s",
                    "message": "Vibration exceeds the normal operating threshold."
                }
            ],
            "recommendation": "Inspect the bearing.",
            "assessment_metadata": {
                "engine_version": "1.0",
                "limitations": ["Synthetic telemetry"]
            },
            "assessed_at": "2026-12-13T08:00:00Z"
        }
        """;

        var handler = new FakeHttpMessageHandler(
            HttpStatusCode.Created,
            json);

        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("http://localhost:8000/")
        };

        var client = new PredictiveEngineClient(httpClient);

        // Act
        var result = await client.RunAssessmentAsync(equipmentId);

        // Assert
        Assert.Equal(assessmentId, result.Id);
        Assert.Equal(equipmentId, result.EquipmentId);
        Assert.Equal(componentId, result.ComponentId);
        Assert.Equal("condition_assessment", result.AssessmentType);
        Assert.Equal("warning", result.OverallCondition);
        Assert.Equal(1, result.FindingCount);
        Assert.Equal("Inspect the bearing.", result.Recommendation);

        var finding = Assert.Single(result.Findings);

        Assert.Equal("vibration_rms", finding.Sensor);
        Assert.Equal("warning", finding.Severity);
        Assert.Equal(7.5, finding.Value);
        Assert.Equal("mm/s", finding.Unit);

        Assert.Equal(
            "Vibration exceeds the normal operating threshold.",
            finding.Message);

        Assert.Equal(
            "1.0",
            result.AssessmentMetadata.GetProperty("engine_version").GetString());
    }

    private sealed class FakeHttpMessageHandler(
        HttpStatusCode statusCode,
        string responseContent) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            var response = new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(
                    responseContent,
                    Encoding.UTF8,
                    "application/json")
            };

            return Task.FromResult(response);
        }
    }
}
