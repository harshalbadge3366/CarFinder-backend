namespace CarFinder.Api.Models;

public sealed record CarRecommendation(
    Car Car,
    decimal Score,
    string Explanation);
