using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EnvioRapido.Domain.Models
{
    public class CotacaoResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("price")]
        public string? Price { get; set; }

        [JsonPropertyName("custom_price")]
        public string? CustomPrice { get; set; }

        [JsonPropertyName("discount")]
        public string? Discount { get; set; }

        [JsonPropertyName("currency")]
        public string? Currency { get; set; }

        [JsonPropertyName("delivery_time")]
        public int? DeliveryTime { get; set; }

        [JsonPropertyName("delivery_range")]
        public DeliveryRange? DeliveryRange { get; set; }

        [JsonPropertyName("custom_delivery_time")]
        public int? CustomDeliveryTime { get; set; }

        [JsonPropertyName("custom_delivery_range")]
        public DeliveryRange? CustomDeliveryRange { get; set; }

        [JsonPropertyName("packages")]
        public List<CotacaoPackage>? Packages { get; set; }

        [JsonPropertyName("additional_services")]
        public AdditionalServices? AdditionalServices { get; set; }

        [JsonPropertyName("additional")]
        public Additional? Additional { get; set; }

        [JsonPropertyName("company")]
        public Company? Company { get; set; }

        [JsonPropertyName("error")]
        public string? Error { get; set; }
    }


   
}