using System.Text.Json.Serialization;

namespace PrologMobile.Models;

public sealed record InventoryAggregation(
    [property: JsonPropertyName("categories")] IReadOnlyList<CategoryInventoryAggregation> Categories);
