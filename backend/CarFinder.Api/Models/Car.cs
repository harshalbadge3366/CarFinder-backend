namespace CarFinder.Api.Models;

public sealed class Car
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Variant { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public FuelType FuelType { get; set; }
    public TransmissionType Transmission { get; set; }
    public decimal Mileage { get; set; }
    public decimal SafetyRating { get; set; }
    public decimal UserRating { get; set; }
    public BodyType BodyType { get; set; }
    public int SeatingCapacity { get; set; }
    public string Engine { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
