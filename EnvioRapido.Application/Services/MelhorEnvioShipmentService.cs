using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using EnvioRapido.Application.DTOs;
using EnvioRapido.Application.Interfaces;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Globalization;

namespace EnvioRapido.Application.Services
{
    public class MelhorEnvioShipmentService : IShipmentCalculatorService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<MelhorEnvioShipmentService> _logger;
        public MelhorEnvioShipmentService(HttpClient httpClient, ILogger<MelhorEnvioShipmentService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<ShipmentCalculateResponseDTO> CalculateAsync(ShipmentCalculateRequestDTO request, CancellationToken ct = default)
        {
            // Validate CEPs
            string fromCep = new string((request?.From?.PostalCode ?? string.Empty).Where(char.IsDigit).ToArray());
            string toCep = new string((request?.To?.PostalCode ?? string.Empty).Where(char.IsDigit).ToArray());
            if (fromCep.Length != 8 || toCep.Length != 8)
            {
                return new ShipmentCalculateResponseDTO
                {
                    Success = false,
                    ErrorCode = "INVALID_CEP",
                    ErrorMessage = "CEP de origem e destino devem conter 8 dígitos."
                };
            }
            if (request?.Package == null || request.Package.Height <= 0 || request.Package.Width <= 0 || request.Package.Length <= 0 || request.Package.Weight <= 0)
            {
                return new ShipmentCalculateResponseDTO
                {
                    Success = false,
                    ErrorCode = "INVALID_DIMENSIONS",
                    ErrorMessage = "Dimensões e peso do pacote devem ser maiores que zero."
                };
            }

            var requestUri = new Uri("/api/v2/me/shipment/calculate", UriKind.Relative);

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, requestUri);

            var json = JsonSerializer.Serialize(request, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });

            httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

            // Log sanitized payload and time
            _logger.LogInformation("[MelhorEnvio] Calculando frete. FromCep={FromCep} ToCep={ToCep} HxWxL={H}x{W}x{L} Weight={Weight}", fromCep, toCep, request.Package.Height, request.Package.Width, request.Package.Length, request.Package.Weight);
            var sw = Stopwatch.StartNew();

            using var response = await _httpClient.SendAsync(httpRequest, ct);
            sw.Stop();
            _logger.LogInformation("[MelhorEnvio] Resposta recebida em {ElapsedMs}ms com status {StatusCode}", sw.ElapsedMilliseconds, (int)response.StatusCode);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                return new ShipmentCalculateResponseDTO { Success = false, ErrorCode = "UNAUTHORIZED", ErrorMessage = "Token inválido ou ausente para Melhor Envio." };
            }
            if ((int)response.StatusCode == 429)
            {
                return new ShipmentCalculateResponseDTO { Success = false, ErrorCode = "RATE_LIMITED", ErrorMessage = "Limite de requisições excedido. Tente novamente mais tarde." };
            }
            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync(ct);
                return new ShipmentCalculateResponseDTO { Success = false, ErrorCode = ((int)response.StatusCode).ToString(), ErrorMessage = string.IsNullOrWhiteSpace(err) ? response.ReasonPhrase : err };
            }

            await using var stream = await response.Content.ReadAsStreamAsync(ct);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

            var offers = new List<ShipmentOfferDTO>();
            if (doc.RootElement.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in doc.RootElement.EnumerateArray())
                {
                    decimal? priceValNullable = null;
                    if (item.TryGetProperty("price", out var priceEl))
                    {
                        if (priceEl.ValueKind == JsonValueKind.Number && priceEl.TryGetDecimal(out var priceNum))
                            priceValNullable = priceNum;
                        else if (priceEl.ValueKind == JsonValueKind.String)
                        {
                            var s = priceEl.GetString();
                            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var priceParsed))
                                priceValNullable = priceParsed;
                        }
                    }

                    int? deliveryTime = null;
                    if (item.TryGetProperty("delivery_time", out var dtEl))
                    {
                        if (dtEl.ValueKind == JsonValueKind.Number)
                            deliveryTime = dtEl.GetInt32();
                        else if (dtEl.ValueKind == JsonValueKind.String && int.TryParse(dtEl.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var dtParsed))
                            deliveryTime = dtParsed;
                    }

                    int? rangeMin = null;
                    int? rangeMax = null;
                    if (item.TryGetProperty("delivery_range", out var drEl))
                    {
                        if (drEl.TryGetProperty("min", out var minEl))
                        {
                            if (minEl.ValueKind == JsonValueKind.Number) rangeMin = minEl.GetInt32();
                            else if (minEl.ValueKind == JsonValueKind.String && int.TryParse(minEl.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var minParsed)) rangeMin = minParsed;
                        }
                        if (drEl.TryGetProperty("max", out var maxEl))
                        {
                            if (maxEl.ValueKind == JsonValueKind.Number) rangeMax = maxEl.GetInt32();
                            else if (maxEl.ValueKind == JsonValueKind.String && int.TryParse(maxEl.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out var maxParsed)) rangeMax = maxParsed;
                        }
                    }

                    string? FlexString(JsonElement el)
                    {
                        return el.ValueKind switch
                        {
                            JsonValueKind.String => el.GetString(),
                            JsonValueKind.Number => el.GetRawText(),
                            JsonValueKind.True => "true",
                            JsonValueKind.False => "false",
                            _ => null
                        };
                    }

                    var offer = new ShipmentOfferDTO
                    {
                        Id = item.TryGetProperty("id", out var idEl) ? FlexString(idEl) : null,
                        Name = item.TryGetProperty("name", out var nameEl) ? FlexString(nameEl) : null,
                        CompanyName = item.TryGetProperty("company", out var compEl) && compEl.TryGetProperty("name", out var compName) ? FlexString(compName) : null,
                        Price = priceValNullable,
                        Currency = item.TryGetProperty("currency", out var curEl) ? FlexString(curEl) : null,
                        DeliveryTime = deliveryTime,
                        DeliveryRangeMin = rangeMin,
                        DeliveryRangeMax = rangeMax,
                        ServiceType = item.TryGetProperty("service", out var svcEl) ? FlexString(svcEl) : null
                    };
                    offers.Add(offer);
                }
            }

            return new ShipmentCalculateResponseDTO { Success = true, Offers = offers };
        }
    }
}
