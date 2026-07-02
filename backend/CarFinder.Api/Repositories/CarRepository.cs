using CarFinder.Api.Data;
using CarFinder.Api.Interfaces;
using CarFinder.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarFinder.Api.Repositories;

public sealed class CarRepository(CarFinderDbContext dbContext) : ICarRepository
{
    public async Task<IReadOnlyList<Car>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var cars = await dbContext.Cars
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return cars
            .OrderBy(car => car.Price)
            .ToArray();
    }

    public Task<Car?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return dbContext.Cars
            .AsNoTracking()
            .SingleOrDefaultAsync(car => car.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyList<Car>> GetByIdsAsync(
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Cars
            .AsNoTracking()
            .Where(car => ids.Contains(car.Id))
            .ToListAsync(cancellationToken);
    }
}
