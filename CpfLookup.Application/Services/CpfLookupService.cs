using CpfLookup.Application.DTOs;
using CpfLookup.Application.Interfaces;
using CpfLookup.Domain.Common;
using CpfLookup.Domain.Interfaces;
using System.Collections.Concurrent;
using System.Globalization;
using System.Text;

namespace CpfLookup.Application.Services;

public class CpfLookupService : ICpfLookupService
{
    private readonly IGovApiClient _govApiClient;

    public CpfLookupService(IGovApiClient govApiClient)
    {
        _govApiClient = govApiClient;
    }

    public async Task<CpfLookupResponse> FindFullCpfAsync(CpfLookupRequest request, CancellationToken cancellationToken)
    {
        string middleDigits = CpfUtils.ExtractMiddleDigits(request.MaskedCpf);

        if (middleDigits.Length != 6)
        {
            return new CpfLookupResponse(null, null, false, "Invalid masked CPF pattern. Expected 6 middle digits (e.g., ***.123.456-**).");
        }

        string? foundCpf = null;
        string? foundName = null;

        // We iterate through all 1000 combinations of the first 3 digits.
        // The last 2 digits (checksum) are calculated automatically.
        // Total possible valid CPFs to check: 1000.

        var options = new ParallelOptions
        {
            MaxDegreeOfParallelism = 10, // Adjust based on API rate limits
            CancellationToken = cancellationToken
        };

        try
        {
            await Parallel.ForEachAsync(Enumerable.Range(0, 1000), options, async (i, ct) =>
            {
                if (foundCpf != null) return;

                string firstThree = i.ToString("D3");
                string firstNine = firstThree + middleDigits;
                string fullCpf = CpfUtils.CalculateChecksum(firstNine);

                string? nameFromApi = await _govApiClient.GetNameByCpfAsync(fullCpf, request.ApiKey, ct);

                if (nameFromApi != null)
                {
                    var apiNameNormalized = RemoveDiacritics(nameFromApi ?? string.Empty);
                    var requestNameNormalized = RemoveDiacritics(request.FullName ?? string.Empty);

                    if (string.Equals(apiNameNormalized, requestNameNormalized, StringComparison.OrdinalIgnoreCase))
                    {
                        foundCpf = fullCpf;
                        foundName = nameFromApi;
                    }
                }
            });
        }
        catch (OperationCanceledException)
        {
            if (foundCpf == null)
                return new CpfLookupResponse(null, null, false, "Search was cancelled.");
        }

        if (foundCpf != null)
        {
            return new CpfLookupResponse(foundCpf, foundName, true, "CPF found successfully.");
        }

        return new CpfLookupResponse(null, null, false, "No matching CPF found for the given name.");
    }

    private static string RemoveDiacritics(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return string.Empty;

        var normalized = text.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder();

        foreach (var ch in normalized)
        {
            var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (uc != UnicodeCategory.NonSpacingMark)
            {
                sb.Append(ch);
            }
        }

        return sb.ToString().Normalize(NormalizationForm.FormC);
    }
}
