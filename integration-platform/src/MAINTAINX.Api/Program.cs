
var builder = WebApplication.CreateBuilder(args);

// Register services
builder.Services.AddOpenApi();

// Build the application
var app = builder.Build();

// Configure the HTTP request pipeline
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

// Start the application
app.Run();
