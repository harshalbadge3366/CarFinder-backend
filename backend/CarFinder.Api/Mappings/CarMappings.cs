using CarFinder.Api.DTOs;
using CarFinder.Api.Models;

namespace CarFinder.Api.Mappings;

public static class CarMappings
{
    public static CarDto ToDto(this Car car)
    {
        return new CarDto(
            car.Id,
            car.Brand,
            car.Model,
            car.Variant,
            car.Price,
            car.FuelType,
            car.Transmission,
            car.Mileage,
            car.SafetyRating,
            car.UserRating,
            car.BodyType,
            car.SeatingCapacity,
            car.Engine,
            car.ImageUrl,
            car.Description);
    }

    public static CarRecommendationDto ToDto(
        this CarRecommendation recommendation)
    {
        return new CarRecommendationDto(
            recommendation.Car.ToDto(),
            recommendation.Score,
            recommendation.Explanation);
    }

    public static RecommendationPreferences ToPreferences(
        this RecommendationRequestDto request)
    {
        return new RecommendationPreferences(
            request.Budget,
            request.FuelType,
            request.Transmission,
            request.BodyType,
            request.SeatingCapacity,
            request.MinimumMileage,
            request.MinimumSafety);
    }
}
