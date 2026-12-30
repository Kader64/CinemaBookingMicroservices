using Microsoft.EntityFrameworkCore;
using MoviesService.Data;
using OpenApiUi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

builder.Services.AddDbContext<MoviesDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("MoviesDb")));

// TODO: Add DbContext (PostgreSQL - movies_db)
// TODO: Add Redis caching
// TODO: Add Logging
// TODO: Register application services / repositories

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseOpenApiUi(config => config.OpenApiSpecPath = "/openapi/v1.json");

    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<MoviesDbContext>();
    await db.Database.MigrateAsync();
    await MoviesDbSeeder.SeedAsync(db);
}

app.MapHealthChecks("/health");
app.MapControllers();
app.Run();
