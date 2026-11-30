using PrologMobile.Models;

namespace PrologMobile.Services;

public interface IRecordsProvider
{
    Task<RecordsCollectionResponse> GetAllRecordsAsync(int pageSize = 20, CancellationToken cancellationToken = default);
}
