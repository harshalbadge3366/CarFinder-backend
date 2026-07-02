using CarFinder.Api.DTOs;
using CarFinder.Api.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CarFinder.Api.Controllers;

[ApiController]
[Route("recommend")]
public sealed class RecommendationsController(ICarService carService)
    : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<IReadOnlyList<CarRecommendationDto>>(
        StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(
        StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<CarRecommendationDto>>> Recommend(
        [FromBody] RecommendationRequestDto request,
        CancellationToken cancellationToken)
    {
        var recommendations = await carService.RecommendAsync(
            request,
            cancellationToken);

        return Ok(recommendations);
    }
}
