using CpfLookup.Domain.Interfaces;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CpfLookup.Infrastructure.ExternalApi;

public class GovApiClient : IGovApiClient
{
    private readonly HttpClient _httpClient;

    public GovApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://api.portaldatransparencia.gov.br/api-de-dados/");
    }

    public async Task<string?> GetNameByCpfAsync(string cpf, string apiKey, CancellationToken cancellationToken)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, $"pessoa-fisica?cpf={cpf}");
            request.Headers.Add("chave-api-dados", apiKey);

            var response = await _httpClient.SendAsync(request, cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(content))
            {
                return null;
            }

            var people = JsonSerializer.Deserialize<GovPersonResponse>(content);
            return people?.Nome;
        }
        catch (Exception)
        {
            return null;
        }
    }
}

public class GovPersonResponse
{
    [JsonPropertyName("nome")]
    public string? Nome { get; set; }
}
