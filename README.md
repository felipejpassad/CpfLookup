# CPF Lookup API - Clean Architecture

This API finds a full Brazilian CPF based on a masked pattern (***.123.456-**) and a full name by consuming the Portal da Transparência API.

## Project Structure

- **CpfLookup.Domain**: Contains the core logic for CPF checksum calculation (`CpfUtils`) and external API interfaces.
- **CpfLookup.Application**: Contains the use cases (`CpfLookupService`) and DTOs. It implements the iterative logic to find the CPF.
- **CpfLookup.Infrastructure**: Implements the `GovApiClient` using `HttpClient` and the provided security token.
- **CpfLookup.Api**: The entry point providing the REST endpoint.

## Optimization Detail
The search space was optimized from **100,000 to 1,000** combinations. Since we know the middle 6 digits, we only iterate through the first 3 digits (000-999). For each combination, the last 2 digits (checksum) are mathematically derived using the official CPF algorithm.

## How to Run

1. Navigate to the API project:
   ```bash
   cd CpfLookupSystem/CpfLookup.Api
   ```
2. Run the application:
   ```bash
   dotnet run
   ```
3. Access the endpoint:
   `GET https://localhost:{port}/api/Cpf/findFullCPF?maskedCpf=***.123.456-**&fullName=John Doe`

## Security Note
The API token is hardcoded in `GovApiClient.cs` as requested for this exercise. In a production environment, this should be moved to secure configuration (e.g., Azure Key Vault or User Secrets).
