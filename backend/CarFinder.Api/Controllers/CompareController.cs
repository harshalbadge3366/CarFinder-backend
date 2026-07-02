using CarFinder.Api.DTOs;
using CarFinder.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarFinder.Api.Controllers;

[ApiController]
[Route("compare")]
public sealed class CompareController(ICarService carService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<IReadOnlyList<CarDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<CarDto>>> Compare(
        [FromBody] CompareRequestDto request,
        CancellationToken cancellationToken)
    {
        var cars = await carService.CompareAsync(
            request.CarIds,
            cancellationToken);

        return cars is null
            ? NotFound(new ProblemDetails
            {
                Title = "Car not found",
                Detail = "One or more selected cars do not exist.",
                Status = StatusCodes.Status404NotFound
            })
            : Ok(cars);
    }
}
