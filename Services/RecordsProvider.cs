using PrologMobile.Models;

namespace PrologMobile.Services;

public sealed class RecordsProvider(IRecordsService recordsService) : IRecordsProvider
{
    public async Task<RecordsCollectionResponse> GetAllRecordsAsync(
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        var allRecords = new List<RecordItem>();
        var seenIds = new HashSet<int>();

        for (var page = 1; ; page++)
        {
            var pageResponse = await recordsService.GetRecordsAsync(page, pageSize, cancellationToken);

            if (!pageResponse.IsSuccessful)
            {
                return new RecordsCollectionResponse(
                    pageResponse.StatusCode,
                    null,
                    pageResponse.ResponseBody,
                    pageResponse.ValidationErrors);
            }

            var pageRecords = pageResponse.Records!;
            foreach (var record in pageRecords)
            {
                if (!seenIds.Add(record.Id))
                {
                    return new RecordsCollectionResponse(
                        pageResponse.StatusCode,
                        null,
                        pageResponse.ResponseBody,
                        [$"The records API returned duplicate id {record.Id} across pages."]);
                }
            }

            allRecords.AddRange(pageRecords);
            if (pageRecords.Count < pageSize)
            {
                return new RecordsCollectionResponse(pageResponse.StatusCode, allRecords, null, []);
            }

            if (page == int.MaxValue)
            {
                return new RecordsCollectionResponse(
                    pageResponse.StatusCode,
                    null,
                    pageResponse.ResponseBody,
                    ["The records API did not reach a final page before the page number limit."]);
            }
        }
    }
}
