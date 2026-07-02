using CarFinder.Api.DTOs;
using CarFinder.Api.Interfaces;
using CarFinder.Api.Mappings;

namespace CarFinder.Api.Services;

public sealed class CarService(
    ICarRepository carRepository,
    IRecommendationService recommendationService) : ICarService
{
    public async Task<IReadOnlyList<CarDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var cars = await carRepository.GetAllAsync(cancellationToken);
        return cars.Select(car => car.ToDto()).ToArray();
    }

    public async Task<CarDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        var car = await carRepository.GetByIdAsync(id, cancellationToken);
        return car?.ToDto();
    }

    public async Task<IReadOnlyList<CarRecommendationDto>> RecommendAsync(
        RecommendationRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var cars = await carRepository.GetAllAsync(cancellationToken);

        return recommendationService
            .Recommend(cars, request.ToPreferences())
            .Select(recommendation => recommendation.ToDto())
            .ToArray();
    }

    public async Task<IReadOnlyList<CarDto>?> CompareAsync(
        IReadOnlyList<int> carIds,
        CancellationToken cancellationToken = default)
    {
        if (carIds.Count != 2 || carIds.Distinct().Count() != 2)
        {
            return null;
        }

        var cars = await carRepository.GetByIdsAsync(carIds, cancellationToken);

        if (cars.Count != 2)
        {
            return null;
        }

        var carsById = cars.ToDictionary(car => car.Id);

        return carIds
            .Select(id => carsById[id].ToDto())
            .ToArray();
    }
}
