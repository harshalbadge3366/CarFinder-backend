using CarFinder.Api.Models;

namespace CarFinder.Api.Interfaces;

public interface IRecommendationService
{
    IReadOnlyList<CarRecommendation> Recommend(
        IEnumerable<Car> cars,
        RecommendationPreferences preferences);
}
