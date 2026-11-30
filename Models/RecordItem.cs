using System.Text.Json.Serialization;

namespace PrologMobile.Models;

public sealed class RecordItem
{
    [JsonPropertyName("id")]
    public required int Id { get; set; }

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("category")]
    public required string Category { get; set; }

    [JsonPropertyName("price")]
    public required decimal Price { get; set; }

    [JsonPropertyName("quantity")]
    public required int Quantity { get; set; }

    [JsonPropertyName("lastUpdated")]
    public required DateTimeOffset LastUpdated { get; set; }
}
