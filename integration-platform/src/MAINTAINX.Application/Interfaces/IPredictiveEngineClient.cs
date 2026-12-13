
namespace MAINTAINX.Application.Interfaces;

public interface IPredictiveEngineClient
{
    Task<bool> CheckHealthAsync(
        CancellationToken cancellationToken = default);
}
