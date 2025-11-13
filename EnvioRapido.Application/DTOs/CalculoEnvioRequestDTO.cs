using System.Text.Json.Serialization;

namespace EnvioRapido.Application.DTOs
{
    public class ShipmentCalculateRequestDTO
    {
        [JsonPropertyName("from")]
        public Address From { get; set; } = new();

        [JsonPropertyName("to")]
        public Address To { get; set; } = new();

        [JsonPropertyName("package")]
        public Package Package { get; set; } = new();
    }

    public class Address
    {
        [JsonPropertyName("postal_code")]
        public string PostalCode { get; set; } = string.Empty;
    }

    public class Package
    {
        [JsonPropertyName("height")]
        public decimal Height { get; set; }

        [JsonPropertyName("width")]
        public decimal Width { get; set; }

        [JsonPropertyName("length")]
        public decimal Length { get; set; }

        [JsonPropertyName("weight")]
        public decimal Weight { get; set; }
    }
}
