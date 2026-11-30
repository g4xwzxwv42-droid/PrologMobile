namespace PrologMobile.Services;

public interface IInventoryAggregationService
{
    Task<RecordsAggregationResponse> GetInventoryAggregationAsync(int pageSize = 20, CancellationToken cancellationToken = default);
}
