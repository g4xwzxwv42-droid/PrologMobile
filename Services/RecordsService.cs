using System.Text.Json;
using PrologMobile.Models;

namespace PrologMobile.Services;

public sealed class RecordsService(HttpClient httpClient) : IRecordsService
{
    public async Task<RecordsResponse> GetRecordsAsync(int page = 1, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        if (httpClient.BaseAddress is null)
        {
            throw new InvalidOperationException("Configure the records API base URL using RecordsApi:BaseUrl.");
        }

        var requestUri = $"/api/records?page={page}&pageSize={pageSize}";
        using var response = await httpClient.GetAsync(requestUri, cancellationToken);
        var responseBody = await response.Content.ReadAsStringAsync(cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return new RecordsResponse(response.StatusCode, null, responseBody, []);
        }

        List<RecordItem>? records;
        try
        {
            using var document = JsonDocument.Parse(responseBody);
            var root = document.RootElement;
            var recordsElement = root.ValueKind switch
            {
                JsonValueKind.Array => root,
                JsonValueKind.Object when root.TryGetProperty("records", out var wrappedRecords) => wrappedRecords,
                _ => throw new JsonException("The JSON root must be an array or an object containing a records array.")
            };
            records = recordsElement.Deserialize<List<RecordItem>>();
        }
        catch (JsonException exception)
        {
            return new RecordsResponse(
                response.StatusCode,
                null,
                responseBody,
                [$"The successful response did not contain a valid records array: {exception.Message}"]);
        }

        if (records is null)
        {
            return new RecordsResponse(
                response.StatusCode,
                null,
                responseBody,
                ["The successful response contained a null records payload."]);
        }

        var validationErrors = ValidateRecords(records, pageSize);
        return new RecordsResponse(
            response.StatusCode,
            validationErrors.Count == 0 ? records : null,
            validationErrors.Count == 0 ? null : responseBody,
            validationErrors);
    }

    private static List<string> ValidateRecords(IReadOnlyList<RecordItem> records, int pageSize)
    {
        var errors = new List<string>();
        if (records.Count > pageSize)
        {
            errors.Add($"The response contained {records.Count} records, exceeding the requested page size of {pageSize}.");
        }

        var seenIds = new HashSet<int>();
        for (var index = 0; index < records.Count; index++)
        {
            var record = records[index];
            var item = $"Record at index {index}";
            if (record is null)
            {
                errors.Add($"{item} is null.");
                continue;
            }

            if (!seenIds.Add(record.Id))
            {
                errors.Add($"{item} has a duplicate id ({record.Id}).");
            }

            if (string.IsNullOrWhiteSpace(record.Name))
            {
                errors.Add($"{item} has a missing or blank name.");
            }

            if (string.IsNullOrWhiteSpace(record.Category))
            {
                errors.Add($"{item} has a missing or blank category.");
            }

            if (record.Quantity < 0)
            {
                errors.Add($"{item} has a negative quantity ({record.Quantity}).");
            }

            if (record.LastUpdated.Offset != TimeSpan.Zero)
            {
                errors.Add($"{item} lastUpdated timestamp is not UTC.");
            }
        }

        return errors;
    }
}
