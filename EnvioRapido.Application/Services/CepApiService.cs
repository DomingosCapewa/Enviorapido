using System.Text.Json;
using EnvioRapido.Application.Interfaces;
using EnvioRapido.Domain.Models;
using Microsoft.AspNetCore.Http.HttpResults;



namespace EnvioRapido.Application.Services
{
    public class CepApiService : IcepApiService
    {
        private readonly HttpClient _http;
        public CepApiService(HttpClient http) => _http = http;

        public async Task<CepResponse> GetAddressByCepAsync(string cep)
        {
            if (string.IsNullOrWhiteSpace(cep)) return null;
            var cleaned = new string(cep.Where(char.IsDigit).ToArray()); 
            if (cleaned.Length != 8) return null;

            var res = await _http.GetAsync($"/ws/{cleaned}/json/");
            if (!res.IsSuccessStatusCode) return null;

            using var stream = await res.Content.ReadAsStreamAsync();
            var doc = await JsonDocument.ParseAsync(stream);

         
            if (doc.RootElement.TryGetProperty("erro", out var erroProp) && erroProp.ValueKind == JsonValueKind.True)
            {
                return null ; //cep invalido
            }
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var dto = JsonSerializer.Deserialize<CepResponse>(doc.RootElement.GetRawText(), options);
            return dto;
        }
    }
}
