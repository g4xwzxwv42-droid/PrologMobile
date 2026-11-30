using System.Text.Json.Serialization;

namespace PrologMobile.Models;

public sealed record CategoryInventoryAggregation(
    [property: JsonPropertyName("category")] string Category,
    [property: JsonPropertyName("totalInventoryValue")] decimal TotalInventoryValue,
    [property: JsonPropertyName("availableRecordCount")] int AvailableRecordCount,
    [property: JsonPropertyName("mostRecentlyUpdated")] MostRecentlyUpdatedRecord MostRecentlyUpdated,
    [property: JsonPropertyName("items")] IReadOnlyList<AggregatedRecordItem> Items);
