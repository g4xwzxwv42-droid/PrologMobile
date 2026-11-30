using System.Net;
using PrologMobile.Models;

namespace PrologMobile.Services;

public sealed record RecordsAggregationResponse(
    HttpStatusCode StatusCode,
    InventoryAggregation? Aggregation,
    string? ResponseBody,
    IReadOnlyList<string> ValidationErrors)
{
    public bool IsSuccessful =>
        (int)StatusCode is >= 200 and < 300 && Aggregation is not null && ValidationErrors.Count == 0;
}
