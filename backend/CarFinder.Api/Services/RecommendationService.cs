using CarFinder.Api.Interfaces;
using CarFinder.Api.Models;

namespace CarFinder.Api.Services;

public sealed class RecommendationService : IRecommendationService
{
    private const int MaximumRecommendations = 5;
    private const decimal BudgetWeight = 0.40m;
    private const decimal SafetyWeight = 0.20m;
    private const decimal MileageWeight = 0.15m;
    private const decimal UserRatingWeight = 0.15m;
    private const decimal PreferenceWeight = 0.10m;

    public IReadOnlyList<CarRecommendation> Recommend(
        IEnumerable<Car> cars,
        RecommendationPreferences preferences)
    {
        ArgumentNullException.ThrowIfNull(cars);
        ArgumentNullException.ThrowIfNull(preferences);
        Validate(preferences);

        return cars
            .Select(car => CreateRecommendation(car, preferences))
            .OrderByDescending(recommendation => recommendation.Score)
            .ThenBy(recommendation => recommendation.Car.Price)
            .Take(MaximumRecommendations)
            .ToArray();
    }

    private static CarRecommendation CreateRecommendation(
        Car car,
        RecommendationPreferences preferences)
    {
        var budgetScore = CalculateBudgetScore(car.Price, preferences.Budget);
        var safetyScore = CalculateSafetyScore(
            car.SafetyRating,
            preferences.MinimumSafety);
        var mileageScore = CalculateMileageScore(
            car.Mileage,
            preferences.MinimumMileage);
        var userRatingScore = NormalizeToPercentage(car.UserRating, 5m);
        var preferenceScore = CalculatePreferenceScore(car, preferences);

        var weightedScore =
            budgetScore * BudgetWeight +
            safetyScore * SafetyWeight +
            mileageScore * MileageWeight +
            userRatingScore * UserRatingWeight +
            preferenceScore * PreferenceWeight;

        return new CarRecommendation(
            car,
            Math.Round(weightedScore, 2, MidpointRounding.AwayFromZero),
            BuildExplanation(car, preferences));
    }

    private static decimal CalculateBudgetScore(decimal price, decimal budget)
    {
        if (price <= 0)
        {
            return 0;
        }

        if (price <= budget)
        {
            return 100;
        }

        var percentageOverBudget = (price - budget) / budget;

        // A car 50% or more over budget receives no budget points.
        return ClampScore(100m - percentageOverBudget * 200m);
    }

    private static decimal CalculateSafetyScore(
        decimal safetyRating,
        decimal minimumSafety)
    {
        var normalizedScore = NormalizeToPercentage(safetyRating, 5m);

        if (minimumSafety <= 0 || safetyRating >= minimumSafety)
        {
            return normalizedScore;
        }

        var thresholdPenalty = ClampScore(safetyRating / minimumSafety * 100m) / 100m;
        return ClampScore(normalizedScore * thresholdPenalty);
    }

    private static decimal CalculateMileageScore(
        decimal mileage,
        decimal minimumMileage)
    {
        if (mileage <= 0)
        {
            return 0;
        }

        if (minimumMileage <= 0)
        {
            return 100;
        }

        var ratioToTarget = mileage / minimumMileage;

        if (ratioToTarget < 1m)
        {
            return ClampScore(ratioToTarget * 80m);
        }

        // Meeting the target earns 80 points; exceeding it by 50% earns 100.
        return ClampScore(80m + (ratioToTarget - 1m) * 40m);
    }

    private static decimal CalculatePreferenceScore(
        Car car,
        RecommendationPreferences preferences)
    {
        var matches = 0;

        matches += car.FuelType == preferences.FuelType ? 1 : 0;
        matches += car.Transmission == preferences.Transmission ? 1 : 0;
        matches += car.BodyType == preferences.BodyType ? 1 : 0;
        matches += car.SeatingCapacity >= preferences.SeatingCapacity ? 1 : 0;

        return matches / 4m * 100m;
    }

    private static decimal NormalizeToPercentage(decimal value, decimal maximum)
    {
        return maximum <= 0
            ? 0
            : ClampScore(value / maximum * 100m);
    }

    private static decimal ClampScore(decimal score)
    {
        return Math.Clamp(score, 0m, 100m);
    }

    private static string BuildExplanation(
        Car car,
        RecommendationPreferences preferences)
    {
        var clauses = new[]
        {
            BuildBudgetExplanation(car.Price, preferences.Budget),
            BuildSafetyExplanation(car.SafetyRating, preferences.MinimumSafety),
            BuildMileageExplanation(car.Mileage, preferences.MinimumMileage),
            $"holds a {car.UserRating:0.#}/5 user rating",
            BuildPreferenceExplanation(car, preferences)
        };

        var carName = string.Join(
            " ",
            new[] { car.Brand, car.Model, car.Variant }
                .Where(value => !string.IsNullOrWhiteSpace(value)));

        return $"The {carName} {string.Join(", ", clauses[..^1])}, and {clauses[^1]}.";
    }

    private static string BuildBudgetExplanation(decimal price, decimal budget)
    {
        if (price <= budget)
        {
            return $"fits within your {FormatIndianCurrency(budget)} budget";
        }

        return
            $"is {FormatIndianCurrency(price - budget)} above your " +
            $"{FormatIndianCurrency(budget)} budget";
    }

    private static string BuildSafetyExplanation(
        decimal safetyRating,
        decimal minimumSafety)
    {
        return safetyRating >= minimumSafety
            ? $"offers a {safetyRating:0.#}-star safety rating"
            : $"has a {safetyRating:0.#}-star safety rating, below your " +
              $"{minimumSafety:0.#}-star minimum";
    }

    private static string BuildMileageExplanation(
        decimal mileage,
        decimal minimumMileage)
    {
        return mileage >= minimumMileage
            ? $"delivers {mileage:0.#} km/l"
            : $"returns {mileage:0.#} km/l, below your " +
              $"{minimumMileage:0.#} km/l target";
    }

    private static string BuildPreferenceExplanation(
        Car car,
        RecommendationPreferences preferences)
    {
        var matchesFuel = car.FuelType == preferences.FuelType;
        var matchesTransmission = car.Transmission == preferences.Transmission;
        var matchesBodyType = car.BodyType == preferences.BodyType;
        var matchesSeats = car.SeatingCapacity >= preferences.SeatingCapacity;
        var matchCount = new[]
        {
            matchesFuel,
            matchesTransmission,
            matchesBodyType,
            matchesSeats
        }.Count(matches => matches);

        if (matchCount == 4)
        {
            return
                $"matches your preferred {ToDisplay(car.Transmission)} " +
                $"{ToDisplay(car.FuelType)} {ToDisplay(car.BodyType)} and " +
                $"{preferences.SeatingCapacity}-seat requirement";
        }

        return $"matches {matchCount} of your 4 vehicle preferences";
    }

    private static string FormatIndianCurrency(decimal amount)
    {
        return amount >= 100_000m
            ? $"₹{amount / 100_000m:0.##} lakh"
            : $"₹{amount:N0}";
    }

    private static string ToDisplay(FuelType fuelType)
    {
        return fuelType switch
        {
            FuelType.Cng => "CNG",
            _ => fuelType.ToString().ToLowerInvariant()
        };
    }

    private static string ToDisplay(TransmissionType transmission)
    {
        return transmission.ToString().ToLowerInvariant();
    }

    private static string ToDisplay(BodyType bodyType)
    {
        return bodyType switch
        {
            BodyType.Suv => "SUV",
            BodyType.Mpv => "MPV",
            _ => bodyType.ToString().ToLowerInvariant()
        };
    }

    private static void Validate(RecommendationPreferences preferences)
    {
        if (preferences.Budget <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(preferences.Budget),
                "Budget must be greater than zero.");
        }

        if (preferences.MinimumSafety is < 0 or > 5)
        {
            throw new ArgumentOutOfRangeException(
                nameof(preferences.MinimumSafety),
                "Minimum safety must be between 0 and 5.");
        }

        if (preferences.MinimumMileage < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(preferences.MinimumMileage),
                "Minimum mileage cannot be negative.");
        }

        if (preferences.SeatingCapacity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(preferences.SeatingCapacity),
                "Seating capacity must be greater than zero.");
        }

        if (!Enum.IsDefined(preferences.FuelType))
        {
            throw new ArgumentOutOfRangeException(
                nameof(preferences.FuelType),
                "Fuel type is not supported.");
        }

        if (!Enum.IsDefined(preferences.Transmission))
        {
            throw new ArgumentOutOfRangeException(
                nameof(preferences.Transmission),
                "Transmission is not supported.");
        }

        if (!Enum.IsDefined(preferences.BodyType))
        {
            throw new ArgumentOutOfRangeException(
                nameof(preferences.BodyType),
                "Body type is not supported.");
        }
    }
}
