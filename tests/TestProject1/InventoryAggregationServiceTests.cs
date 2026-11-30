using System.Net;
using PrologMobile.Models;
using PrologMobile.Services;

namespace TestProject1;

[TestClass]
public sealed class InventoryAggregationServiceTests
{
    [TestMethod]
    public async Task GetInventoryAggregationAsync_TransformsAndOrdersRecordsByCategoryAndId()
    {
        var records = new[]
        {
            CreateRecord(9, "B item", "B", 4.5m, 2, "2025-01-03T00:00:00Z"),
            CreateRecord(3, "A newest higher id", "A", 3m, 4, "2025-01-02T01:00:00Z"),
            CreateRecord(2, "A unavailable", "A", 100m, 0, "2025-01-01T00:00:00Z"),
            CreateRecord(1, "A newest lower id", "A", 2.5m, 3, "2025-01-02T03:00:00+02:00")
        };
        var service = new InventoryAggregationService(new StubRecordsProvider(
            new RecordsCollectionResponse(HttpStatusCode.OK, records, null, [])));

        var result = await service.GetInventoryAggregationAsync();

        Assert.IsTrue(result.IsSuccessful);
        Assert.IsNotNull(result.Aggregation);
        Assert.AreEqual(2, result.Aggregation.Categories.Count);

        var categoryA = result.Aggregation.Categories[0];
        Assert.AreEqual("A", categoryA.Category);
        Assert.AreEqual(19.5m, categoryA.TotalInventoryValue);
        Assert.AreEqual(2, categoryA.AvailableRecordCount);
        Assert.AreEqual(1, categoryA.MostRecentlyUpdated.Id);
        Assert.AreEqual("A newest lower id", categoryA.MostRecentlyUpdated.Name);
        Assert.AreEqual(DateTime.Parse("2025-01-02T01:00:00Z").ToUniversalTime(), categoryA.MostRecentlyUpdated.LastUpdated);
        CollectionAssert.AreEqual(new[] { 1, 2, 3 }, categoryA.Items.Select(item => item.Id).ToArray());

        var categoryB = result.Aggregation.Categories[1];
        Assert.AreEqual("B", categoryB.Category);
        Assert.AreEqual(9m, categoryB.TotalInventoryValue);
        Assert.AreEqual(1, categoryB.AvailableRecordCount);
    }

    [TestMethod]
    public async Task GetInventoryAggregationAsync_ReturnsValidationErrorWhenTotalsOverflow()
    {
        var records = new[]
        {
            CreateRecord(1, "Overflow", "A", decimal.MaxValue, 2, "2025-01-01T00:00:00Z")
        };
        var service = new InventoryAggregationService(new StubRecordsProvider(
            new RecordsCollectionResponse(HttpStatusCode.OK, records, null, [])));

        var result = await service.GetInventoryAggregationAsync();

        Assert.IsFalse(result.IsSuccessful);
        Assert.IsNull(result.Aggregation);
        CollectionAssert.AreEqual(
            new[] { "The inventory totals exceeded the supported numeric range." },
            result.ValidationErrors.ToArray());
    }

    private static RecordItem CreateRecord(
        int id,
        string name,
        string category,
        decimal price,
        int quantity,
        string lastUpdated) => new()
        {
            Id = id,
            Name = name,
            Category = category,
            Price = price,
            Quantity = quantity,
            LastUpdated = DateTimeOffset.Parse(lastUpdated)
        };

    private sealed class StubRecordsProvider(RecordsCollectionResponse response) : IRecordsProvider
    {
        public Task<RecordsCollectionResponse> GetAllRecordsAsync(
            int pageSize = 20,
            CancellationToken cancellationToken = default) => Task.FromResult(response);
    }
}
