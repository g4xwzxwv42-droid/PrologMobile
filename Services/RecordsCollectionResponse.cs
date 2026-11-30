using System.Net;
using PrologMobile.Models;

namespace PrologMobile.Services;

public sealed record RecordsCollectionResponse(
    HttpStatusCode StatusCode,
    IReadOnlyList<RecordItem>? Records,
    string? ResponseBody,
    IReadOnlyList<string> ValidationErrors)
{
    public bool IsSuccessful =>
        (int)StatusCode is >= 200 and < 300 && Records is not null && ValidationErrors.Count == 0;
}
