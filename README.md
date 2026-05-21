# CPF Lookup API - Clean Architecture (Security Update)

This API finds a full Brazilian CPF based on a masked pattern (***.123.456-**) and a full name by consuming the Portal da Transparência API.

## Security Update
The API key is no longer hardcoded. Every request must now provide its own API key through the `apiKey` query parameter.

## Project Structure
- **CpfLookup.Domain**: Logic for CPF checksum calculation.
- **CpfLookup.Application**: Orchestrates the search logic (optimized to 1,000 checks).
- **CpfLookup.Infrastructure**: External API client.
- **CpfLookup.Api**: REST endpoint.

## How to Run
1. `cd CpfLookupSystem/CpfLookup.Api`
2. `dotnet run`
3. Access: `GET /api/Cpf/findFullCPF?maskedCpf=***.123.456-**&fullName=NAME&apiKey=YOUR_TOKEN`
