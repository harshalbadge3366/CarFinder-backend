using System.ComponentModel.DataAnnotations;
using CarFinder.Api.Models;

namespace CarFinder.Api.DTOs;

public sealed class RecommendationRequestDto
{
    [Range(typeof(decimal), "100000", "100000000")]
    public decimal Budget { get; init; }

    [EnumDataType(typeof(FuelType))]
    public FuelType FuelType { get; init; }

    [EnumDataType(typeof(TransmissionType))]
    public TransmissionType Transmission { get; init; }

    [EnumDataType(typeof(BodyType))]
    public BodyType BodyType { get; init; }

    [Range(2, 9)]
    public int SeatingCapacity { get; init; }

    [Range(typeof(decimal), "0", "1000")]
    public decimal MinimumMileage { get; init; }

    [Range(typeof(decimal), "0", "5")]
    public decimal MinimumSafety { get; init; }
}
