namespace CarFinder.Api.Models;

public sealed record RecommendationPreferences(
    decimal Budget,
    FuelType FuelType,
    TransmissionType Transmission,
    BodyType BodyType,
    int SeatingCapacity,
    decimal MinimumMileage,
    decimal MinimumSafety);
