namespace CpfLookup.Application.DTOs;

public record CpfLookupRequest(string MaskedCpf, string FullName);

public record CpfLookupResponse(string? FullCpf, bool Success, string Message);
