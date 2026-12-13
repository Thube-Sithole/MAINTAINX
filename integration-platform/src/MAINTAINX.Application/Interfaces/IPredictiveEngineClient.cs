
using MAINTAINX.Application.Contracts.PredictiveEngine;

namespace MAINTAINX.Application.Interfaces;

public interface IPredictiveEngineClient
{
    Task<bool> CheckHealthAsync(
        CancellationToken cancellationToken = default);

    Task<PredictiveEngineAssessmentResponse> RunAssessmentAsync(
        Guid equipmentId,
        CancellationToken cancellationToken = default);
}
