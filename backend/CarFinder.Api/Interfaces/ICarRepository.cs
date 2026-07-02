using CarFinder.Api.Models;

namespace CarFinder.Api.Interfaces;

public interface ICarRepository
{
    Task<IReadOnlyList<Car>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<Car?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Car>> GetByIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken = default);
}
