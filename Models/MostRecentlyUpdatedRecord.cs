using System.Text.Json.Serialization;

namespace PrologMobile.Models;

public sealed record MostRecentlyUpdatedRecord(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("lastUpdated")] DateTime LastUpdated);
