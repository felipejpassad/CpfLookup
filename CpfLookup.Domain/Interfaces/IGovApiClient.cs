namespace CpfLookup.Domain.Interfaces;

public interface IGovApiClient
{
    Task<string?> GetNameByCpfAsync(string cpf, CancellationToken cancellationToken);
}
