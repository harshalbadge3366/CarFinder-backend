using System.Text.Json.Serialization;
using CarFinder.Api.Data;
using CarFinder.Api.Interfaces;
using CarFinder.Api.Repositories;
using CarFinder.Api.Seed;
using CarFinder.Api.Services;
using Microsoft.EntityFrameworkCore;

const string FrontendCorsPolicy = "Frontend";

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var connectionString = builder.Configuration.GetConnectionString(
        "CarFinderDatabase")
    ?? throw new InvalidOperationException(
        "Connection string 'CarFinderDatabase' is not configured.");

builder.Services.AddDbContext<CarFinderDbContext>(options =>
    options.UseSqlite(connectionString));
builder.Services.AddScoped<ICarRepository, CarRepository>();
builder.Services.AddScoped<ICarService, CarService>();
builder.Services.AddSingleton<IRecommendationService, RecommendationService>();

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>()
    ?? [];

builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(FrontendCorsPolicy);
app.UseAuthorization();
app.MapControllers();

await using (var scope = app.Services.CreateAsyncScope())
{
    var dbContext = scope.ServiceProvider
        .GetRequiredService<CarFinderDbContext>();

    await dbContext.Database.MigrateAsync();
    await CarSeeder.SeedAsync(dbContext);
}

app.Run();

public partial class Program;
