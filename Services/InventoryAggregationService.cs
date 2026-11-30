using PrologMobile.Models;

namespace PrologMobile.Services;

public sealed class InventoryAggregationService(IRecordsProvider recordsProvider) : IInventoryAggregationService
{
    public async Task<RecordsAggregationResponse> GetInventoryAggregationAsync(
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var recordsResponse = await recordsProvider.GetAllRecordsAsync(pageSize, cancellationToken);
        if (!recordsResponse.IsSuccessful)
        {
            return new RecordsAggregationResponse(
                recordsResponse.StatusCode,
                null,
                recordsResponse.ResponseBody,
                recordsResponse.ValidationErrors);
        }

        try
        {
            var categories = recordsResponse.Records!
                .GroupBy(record => record.Category, StringComparer.Ordinal)
                .Select(group =>
                {
                    var mostRecentlyUpdated = group
                        .OrderByDescending(record => record.LastUpdated)
                        .ThenBy(record => record.Id)
                        .First();

                    return new CategoryInventoryAggregation(
                        group.Key,
                        group.Sum(record => record.Price * record.Quantity),
                        group.Count(record => record.Quantity > 0),
                        new MostRecentlyUpdatedRecord(
                            mostRecentlyUpdated.Id,
                            mostRecentlyUpdated.Name,
                            mostRecentlyUpdated.LastUpdated.UtcDateTime),
                        group
                            .OrderBy(record => record.Id)
                            .Select(record => new AggregatedRecordItem(
                                record.Id,
                                record.Name,
                                record.Price,
                                record.Quantity,
                                record.LastUpdated.UtcDateTime))
                            .ToArray());
                })
                .OrderBy(category => category.Category, StringComparer.Ordinal)
                .ToArray();

            return new RecordsAggregationResponse(
                recordsResponse.StatusCode,
                new InventoryAggregation(categories),
                null,
                []);
        }
        catch (OverflowException)
        {
            return new RecordsAggregationResponse(
                recordsResponse.StatusCode,
                null,
                null,
                ["The inventory totals exceeded the supported numeric range."]);
        }
    }
}
