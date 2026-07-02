using System.ComponentModel.DataAnnotations;

namespace CarFinder.Api.DTOs;

public sealed class CompareRequestDto : IValidatableObject
{
    [Required]
    [MinLength(2)]
    [MaxLength(2)]
    public int[] CarIds { get; init; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (CarIds.Any(id => id <= 0))
        {
            yield return new ValidationResult(
                "Car IDs must be positive.",
                [nameof(CarIds)]);
        }

        if (CarIds.Distinct().Count() != CarIds.Length)
        {
            yield return new ValidationResult(
                "Select two different cars.",
                [nameof(CarIds)]);
        }
    }
}
