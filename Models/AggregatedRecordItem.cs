using System.Text.Json.Serialization;

namespace PrologMobile.Models;

public sealed record AggregatedRecordItem(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("price")] decimal Price,
    [property: JsonPropertyName("quantity")] int Quantity,
    [property: JsonPropertyName("lastUpdated")] DateTime LastUpdated);
