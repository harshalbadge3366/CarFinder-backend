using CarFinder.Api.Models;

namespace CarFinder.Api.DTOs;

public sealed record CarDto(
    int Id,
    string Brand,
    string Model,
    string Variant,
    decimal Price,
    FuelType FuelType,
    TransmissionType Transmission,
    decimal Mileage,
    decimal SafetyRating,
    decimal UserRating,
    BodyType BodyType,
    int SeatingCapacity,
    string Engine,
    string ImageUrl,
    string Description);
