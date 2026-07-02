using CarFinder.Api.DTOs;
using CarFinder.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarFinder.Api.Controllers;

[ApiController]
[Route("cars")]
public sealed class CarsController(ICarService carService) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CarDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CarDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var cars = await carService.GetAllAsync(cancellationToken);
        return Ok(cars);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType<CarDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CarDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var car = await carService.GetByIdAsync(id, cancellationToken);

        return car is null
            ? NotFound(new ProblemDetails
            {
                Title = "Car not found",
                Detail = $"No car exists with ID {id}.",
                Status = StatusCodes.Status404NotFound
            })
            : Ok(car);
    }
}
