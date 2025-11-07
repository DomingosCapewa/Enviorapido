using System.Text.Json;
using System.Text;
using EnvioRapido.Application.DTOs;
using EnvioRapido.Application.Interfaces;
using EnvioRapido.Domain.Models;

namespace EnvioRapido.Application.Services
{
    public class CotacaoApiService : ICotacaoApiService
    {
        private readonly HttpClient _httpClient;
        public CotacaoApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }


        public async Task<List<CotacaoResponse>> GetCotacaoAsync(CepResponse resposta, EnviosDTO dados)
        {
            if (dados == null) throw new ArgumentNullException(nameof(dados));

            try
            {
                var fromPostal = (dados.CepOrigem ?? string.Empty).Replace("-", string.Empty);
                var toPostal = (dados.CepDestino ?? string.Empty).Replace("-", string.Empty);

                var packageDict = new Dictionary<string, object>
                {
                    ["height"] = Math.Max(1, (int)Math.Round(dados.AlturaCaixa)),
                    ["width"] = Math.Max(1, (int)Math.Round(dados.LarguraCaixa)),
                    ["length"] = Math.Max(1, (int)Math.Round(dados.ComprimentoCaixa)),
                    ["weight"] = (double)(dados.Peso > 0 ? dados.Peso : 0.3m)
                };

                var payload = new Dictionary<string, object>
                {
                    ["from"] = new Dictionary<string, string> { ["postal_code"] = fromPostal },
                    ["to"] = new Dictionary<string, string> { ["postal_code"] = toPostal },
                    ["package"] = packageDict
                };
                var json = JsonSerializer.Serialize(payload);
                using var content = new StringContent(json, Encoding.UTF8, "application/json");

                var res = await _httpClient.PostAsync("me/shipment/calculate", content);
                if (!res.IsSuccessStatusCode)
                {
                    return new List<CotacaoResponse>();
                }

                using var stream = await res.Content.ReadAsStreamAsync();
                var deserializeOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

                var list = await JsonSerializer.DeserializeAsync<List<CotacaoResponse>>(stream, deserializeOptions);
                return list ?? new List<CotacaoResponse>();
            }
            catch (Exception ex)
            {
                throw new ApplicationException("Erro ao obter cotação.", ex);
            }
        }
    }
}
