
using MAINTAINX.Application.Interfaces;
using MAINTAINX.Infrastructure.PredictiveEngine;

var builder = WebApplication.CreateBuilder(args);

// Register OpenAPI
builder.Services.AddOpenApi();

// Configure the Python predictive engine client
var predictiveEngineUrl =
    builder.Configuration["PredictiveEngine:BaseUrl"]
    ?? throw new InvalidOperationException(
        "PredictiveEngine:BaseUrl is not configured.");

builder.Services.AddHttpClient<IPredictiveEngineClient, PredictiveEngineClient>(
    client =>
    {
        client.BaseAddress = new Uri(predictiveEngineUrl);
        client.Timeout = TimeSpan.FromSeconds(30);
    });

// Build application
var app = builder.Build();

// Configure HTTP pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// MAINTAINX health endpoint
app.MapGet("/health", () =>
{
    return Results.Ok(new
    {
        Status = "Healthy",
        Service = "MAINTAINX Integration Platform"
    });
})
.WithName("GetHealth");

// Python predictive engine health endpoint
app.MapGet("/api/integrations/predictive-engine/health",
    async (
        IPredictiveEngineClient predictiveEngine,
        CancellationToken cancellationToken) =>
    {
        var isHealthy = await predictiveEngine.CheckHealthAsync(
            cancellationToken);

        if (!isHealthy)
        {
            return Results.Json(
                new
                {
                    Status = "Unavailable",
                    Service = "MAINTAINX Predictive Engine"
                },
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }

        return Results.Ok(new
        {
            Status = "Healthy",
            Service = "MAINTAINX Predictive Engine"
        });
    })
    .WithName("CheckPredictiveEngineHealth");

// Start application
app.Run();
