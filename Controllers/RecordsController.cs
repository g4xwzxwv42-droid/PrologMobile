using Microsoft.AspNetCore.Mvc;
using PrologMobile.Models;
using PrologMobile.Services;

namespace PrologMobile.Controllers;

[ApiController]
[Route("api/records")]
public sealed class RecordsController(IInventoryAggregationService aggregationService) : ControllerBase
{
    [HttpGet("aggregation")]
    [EndpointSummary("Get inventory aggregation")]
    [EndpointDescription("Returns inventory totals grouped by category. The optional pageSize query parameter controls the upstream records page size. Upstream API errors are forwarded; invalid upstream data returns 502.")]
    [ProducesResponseType(typeof(InventoryAggregation), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> GetInventoryAggregation(
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        if (pageSize < 1)
        {
            return BadRequest(new { message = "pageSize must be greater than zero." });
        }

        var result = await aggregationService.GetInventoryAggregationAsync(pageSize, cancellationToken);
        if (result.IsSuccessful)
        {
            return Ok(result.Aggregation);
        }

        if ((int)result.StatusCode is < 200 or >= 300)
        {
            return StatusCode((int)result.StatusCode, new
            {
                message = "The upstream records API returned a non-success response.",
                upstreamStatusCode = (int)result.StatusCode,
                upstreamBody = result.ResponseBody,
                validationErrors = result.ValidationErrors
            });
        }

        return StatusCode(StatusCodes.Status502BadGateway, new
        {
            message = "The upstream records response could not be aggregated.",
            validationErrors = result.ValidationErrors
        });
    }
}
