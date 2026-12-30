var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHealthChecks();
// TODO: Add CORS policy
// TODO: Add Rate Limiting
// TODO: Add JWT Authentication
// TODO: Add Authorization policies
// TODO: Add YARP Reverse Proxy (+ in appsettings.json)
// TODO: Add Logging


var app = builder.Build();

// TODO: Enable HTTPS Redirection
// TODO: Enable CORS
// TODO: Enable Rate Limiter
// TODO: Enable Authentication
// TODO: Enable Authorization
app.MapHealthChecks("/health");
app.MapGet("/", () => Results.Ok("API Gateway is running"));


// TODO: Enable YARP Reverse Proxy
app.Run();
