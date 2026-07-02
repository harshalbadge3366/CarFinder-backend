using CarFinder.Api.DTOs;

namespace CarFinder.Api.Interfaces;

public interface ICarService
{
    Task<IReadOnlyList<CarDto>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<CarDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CarRecommendationDto>> RecommendAsync(
        RecommendationRequestDto request,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CarDto>?> CompareAsync(
        IReadOnlyList<int> carIds,
        CancellationToken cancellationToken = default);
}
