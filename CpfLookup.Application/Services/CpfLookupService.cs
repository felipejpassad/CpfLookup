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
            return new CpfLookupResponse(null, false, "Invalid masked CPF pattern. Expected 6 middle digits (e.g., ***.123.456-**).");
        }

        string? foundCpf = null;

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

                string? nameFromApi = await _govApiClient.GetNameByCpfAsync(fullCpf, ct);

                if (nameFromApi != null && string.Equals(nameFromApi, request.FullName, StringComparison.OrdinalIgnoreCase))
                {
                    foundCpf = fullCpf;
                }
            });
        }
        catch (OperationCanceledException)
        {
            if (foundCpf == null)
                return new CpfLookupResponse(null, false, "Search was cancelled.");
        }

        if (foundCpf != null)
        {
            return new CpfLookupResponse(foundCpf, true, "CPF found successfully.");
        }

        return new CpfLookupResponse(null, false, "No matching CPF found for the given name.");
    }
}
