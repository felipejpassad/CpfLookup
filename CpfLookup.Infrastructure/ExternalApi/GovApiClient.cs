using CpfLookup.Domain.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CpfLookup.Infrastructure.ExternalApi;

public class GovApiClient : IGovApiClient
{
    private readonly HttpClient _httpClient;
    private const string ApiToken = "1b0581250f3cc9c9f73ed8c26b7e2a0d";

    public GovApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://api.portaldatransparencia.gov.br/api-de-dados/");
        _httpClient.DefaultRequestHeaders.Add("chave-api-dados", ApiToken);
    }

    public async Task<string?> GetNameByCpfAsync(string cpf, CancellationToken cancellationToken)
    {
        try
        {
            // The API expects the CPF as a query parameter
            var response = await _httpClient.GetAsync($"pessoa-fisica?cpf={cpf}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }


            var content = await response.Content.ReadAsStringAsync(cancellationToken);

            // Verifica se veio vazio
            if (string.IsNullOrWhiteSpace(content))
            {
                return null;
            }

            var people = JsonSerializer.Deserialize<GovPersonResponse>(content);

            return people?.Nome;

        }
        catch (Exception)
        {
            // In a real app, log the error
            return null;
        }
    }
}

public class GovPersonResponse
{
    [JsonPropertyName("nome")]
    public string? Nome { get; set; }
}
