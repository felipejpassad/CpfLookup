namespace CpfLookup.Application.DTOs;

public record CpfLookupRequest(string MaskedCpf, string FullName, string ApiKey);

public record CpfLookupResponse(string? FullCpf, string? FullName, bool Success, string Message);
