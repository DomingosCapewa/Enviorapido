using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using EnvioRapido.Application.DTOs;
using EnvioRapido.Application.Interfaces;

namespace EnvioRapido.Application.Services
{
    public class MelhorEnvioShipmentService : IShipmentCalculatorService
    {
        private readonly HttpClient _httpClient;
        public MelhorEnvioShipmentService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> CalculateAsync(ShipmentCalculateRequestDTO request, CancellationToken ct = default)
        {
            var requestUri = new Uri("/api/v2/me/shipment/calculate", UriKind.Relative);

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, requestUri);

            var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });

            httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

            using var response = await _httpClient.SendAsync(httpRequest, ct);
            response.EnsureSuccessStatusCode();
            var content = await response.Content.ReadAsStringAsync(ct);
            return content;
        }
    }
}
