using System.Text.Json;

namespace AddressManager.Services;

public class ViaCepService : IViaCepService
{
    private readonly HttpClient _httpClient;

    public ViaCepService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://viacep.com.br/");
    }

    public async Task<ViaCepResponse?> BuscarEnderecoPorCepAsync(string cep)
    {
        var cepNumerico = new string(cep.Where(char.IsDigit).ToArray());
        if (cepNumerico.Length != 8) return null;

        var response = await _httpClient.GetAsync($"ws/{cepNumerico}/json/");
        if (!response.IsSuccessStatusCode) return null;

        var json = await response.Content.ReadAsStringAsync();
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var resultado = JsonSerializer.Deserialize<ViaCepResponse>(json, options);

        if (resultado?.Erro == true) return null;
        return resultado;
    }
}
