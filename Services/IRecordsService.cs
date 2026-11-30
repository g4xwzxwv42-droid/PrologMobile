using PrologMobile.Models;

namespace PrologMobile.Services;

public interface IRecordsService
{
    Task<RecordsResponse> GetRecordsAsync(int page = 1, int pageSize = 20, CancellationToken cancellationToken = default);
}
