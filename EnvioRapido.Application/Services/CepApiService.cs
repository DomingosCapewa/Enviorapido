using System.Text.Json;

using EnvioRapido.Application.Interfaces;
using EnvioRapido.Domain.Models;

namespace EnvioRapido.Application.Services
{
    public class CepApiService : IcepApiService
    {
        private readonly HttpClient _http;
        public CepApiService(HttpClient http) => _http = http;

        public async Task<ConsultaCepResult> GetAddressByCepAsync(string cep)
        {
            if (string.IsNullOrWhiteSpace(cep))
                return ConsultaCepResult.Invalid("CEP está vazio ou nulo");

            var cleaned = new string(cep.Where(char.IsDigit).ToArray());
            if (cleaned.Length != 8)
                return ConsultaCepResult.Invalid("CEP deve conter 8 dígitos");

            var res = await _http.GetAsync($"/ws/{cleaned}/json/");
            if (!res.IsSuccessStatusCode)
            {
                if (res.StatusCode == System.Net.HttpStatusCode.NotFound || res.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    return ConsultaCepResult.NotFound();
                return ConsultaCepResult.Failure($"Erro ao consultar serviço de CEP: {res.StatusCode}");
            }

            using var stream = await res.Content.ReadAsStreamAsync();
            var doc = await JsonDocument.ParseAsync(stream);

            if (doc.RootElement.TryGetProperty("erro", out var erroProp) && erroProp.ValueKind == JsonValueKind.True)
            {
                return ConsultaCepResult.NotFound("CEP não encontrado");
            }

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var dto = JsonSerializer.Deserialize<CepResponse>(doc.RootElement.GetRawText(), options);
            if (dto == null) return ConsultaCepResult.Failure("Resposta do serviço de CEP estava em formato inesperado");
            return ConsultaCepResult.Ok(dto);
        }
    }
}
