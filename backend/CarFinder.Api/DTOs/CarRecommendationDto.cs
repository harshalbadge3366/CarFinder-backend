namespace CarFinder.Api.DTOs;

public sealed record CarRecommendationDto(
    CarDto Car,
    decimal Score,
    string Explanation);
