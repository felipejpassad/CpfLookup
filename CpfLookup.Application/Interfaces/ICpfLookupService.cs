using CpfLookup.Application.DTOs;

namespace CpfLookup.Application.Interfaces;

public interface ICpfLookupService
{
    Task<CpfLookupResponse> FindFullCpfAsync(CpfLookupRequest request, CancellationToken cancellationToken);
}
