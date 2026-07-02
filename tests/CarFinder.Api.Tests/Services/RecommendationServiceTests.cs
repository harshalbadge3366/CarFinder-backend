using CarFinder.Api.Models;
using CarFinder.Api.Services;

namespace CarFinder.Api.Tests.Services;

public sealed class RecommendationServiceTests
{
    private readonly RecommendationService _service = new();

    [Fact]
    public void Recommend_ReturnsTopFiveInDescendingScoreOrder()
    {
        var cars = Enumerable.Range(1, 6)
            .Select(index => CreateCar(
                id: index,
                userRating: index switch
                {
                    1 => 1m,
                    2 => 2m,
                    3 => 3m,
                    4 => 4m,
                    5 => 4.5m,
                    _ => 5m
                }))
            .ToArray();

        var recommendations = _service.Recommend(cars, CreatePreferences());

        Assert.Equal(5, recommendations.Count);
        Assert.Equal(new[] { 6, 5, 4, 3, 2 }, recommendations.Select(x => x.Car.Id));
        Assert.True(recommendations
            .Zip(recommendations.Skip(1), (current, next) => current.Score >= next.Score)
            .All(isDescending => isDescending));
    }

    [Fact]
    public void Recommend_AppliesBudgetWeightMoreStronglyThanPreferenceWeight()
    {
        var withinBudget = CreateCar(id: 1);
        withinBudget.FuelType = FuelType.Diesel;
        withinBudget.Transmission = TransmissionType.Manual;
        withinBudget.BodyType = BodyType.Sedan;
        withinBudget.SeatingCapacity = 4;

        var matchingButOverBudget = CreateCar(id: 2);
        matchingButOverBudget.Price = 1_440_000m;

        var recommendations = _service.Recommend(
            new[] { matchingButOverBudget, withinBudget },
            CreatePreferences());

        Assert.Equal(1, recommendations[0].Car.Id);
    }

    [Fact]
    public void Recommend_GeneratesReadableExplanation()
    {
        var recommendation = Assert.Single(
            _service.Recommend(new[] { CreateCar(id: 1) }, CreatePreferences()));

        Assert.Contains("₹12 lakh budget", recommendation.Explanation);
        Assert.Contains("5-star safety rating", recommendation.Explanation);
        Assert.Contains("automatic petrol SUV", recommendation.Explanation);
        Assert.Contains("5-seat requirement", recommendation.Explanation);
    }

    [Fact]
    public void Recommend_RejectsInvalidPreferences()
    {
        var preferences = CreatePreferences() with { Budget = 0m };

        Assert.Throws<ArgumentOutOfRangeException>(
            () => _service.Recommend(new[] { CreateCar(id: 1) }, preferences));
    }

    private static RecommendationPreferences CreatePreferences()
    {
        return new RecommendationPreferences(
            Budget: 1_200_000m,
            FuelType: FuelType.Petrol,
            Transmission: TransmissionType.Automatic,
            BodyType: BodyType.Suv,
            SeatingCapacity: 5,
            MinimumMileage: 15m,
            MinimumSafety: 4m);
    }

    private static Car CreateCar(int id, decimal userRating = 4.5m)
    {
        return new Car
        {
            Id = id,
            Brand = "Hyundai",
            Model = "Creta",
            Variant = "SX",
            Price = 1_100_000m,
            FuelType = FuelType.Petrol,
            Transmission = TransmissionType.Automatic,
            Mileage = 18.4m,
            SafetyRating = 5m,
            UserRating = userRating,
            BodyType = BodyType.Suv,
            SeatingCapacity = 5,
            Engine = "1.5L",
            ImageUrl = "https://example.com/creta.jpg",
            Description = "Compact SUV"
        };
    }
}
