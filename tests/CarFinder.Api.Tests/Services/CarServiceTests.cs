using CarFinder.Api.DTOs;
using CarFinder.Api.Interfaces;
using CarFinder.Api.Models;
using CarFinder.Api.Services;

namespace CarFinder.Api.Tests.Services;

public sealed class CarServiceTests
{
    [Fact]
    public async Task RecommendAsync_ReturnsFiveMappedRecommendations()
    {
        var repository = new FakeCarRepository(
            Enumerable.Range(1, 6)
                .Select(id => CreateCar(id, userRating: id * 0.8m))
                .ToArray());
        var service = new CarService(repository, new RecommendationService());

        var recommendations = await service.RecommendAsync(CreateRequest());

        Assert.Equal(5, recommendations.Count);
        Assert.Equal(6, recommendations[0].Car.Id);
        Assert.All(recommendations, recommendation =>
        {
            Assert.InRange(recommendation.Score, 0m, 100m);
            Assert.NotEmpty(recommendation.Explanation);
        });
    }

    [Fact]
    public async Task CompareAsync_PreservesRequestedOrder()
    {
        var repository = new FakeCarRepository(
            [CreateCar(1), CreateCar(2)]);
        var service = new CarService(repository, new RecommendationService());

        var cars = await service.CompareAsync([2, 1]);

        Assert.NotNull(cars);
        Assert.Equal(new[] { 2, 1 }, cars.Select(car => car.Id));
    }

    [Fact]
    public async Task CompareAsync_ReturnsNullWhenACarDoesNotExist()
    {
        var repository = new FakeCarRepository([CreateCar(1)]);
        var service = new CarService(repository, new RecommendationService());

        var cars = await service.CompareAsync([1, 99]);

        Assert.Null(cars);
    }

    private static RecommendationRequestDto CreateRequest()
    {
        return new RecommendationRequestDto
        {
            Budget = 1_500_000m,
            FuelType = FuelType.Petrol,
            Transmission = TransmissionType.Automatic,
            BodyType = BodyType.Suv,
            SeatingCapacity = 5,
            MinimumMileage = 15m,
            MinimumSafety = 4m
        };
    }

    private static Car CreateCar(int id, decimal userRating = 4.5m)
    {
        return new Car
        {
            Id = id,
            Brand = "Brand",
            Model = $"Model {id}",
            Variant = "Automatic",
            Price = 1_200_000m,
            FuelType = FuelType.Petrol,
            Transmission = TransmissionType.Automatic,
            Mileage = 18m,
            SafetyRating = 5m,
            UserRating = Math.Min(userRating, 5m),
            BodyType = BodyType.Suv,
            SeatingCapacity = 5,
            Engine = "1.5L Petrol",
            ImageUrl = "https://example.com/car.jpg",
            Description = "Test car"
        };
    }

    private sealed class FakeCarRepository(IReadOnlyList<Car> cars)
        : ICarRepository
    {
        public Task<IReadOnlyList<Car>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(cars);
        }

        public Task<Car?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult(cars.SingleOrDefault(car => car.Id == id));
        }

        public Task<IReadOnlyList<Car>> GetByIdsAsync(
            IReadOnlyCollection<int> ids,
            CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<Car>>(
                cars.Where(car => ids.Contains(car.Id)).ToArray());
        }
    }
}
