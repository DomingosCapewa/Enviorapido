using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EnvioRapido.Domain.Models
{
    public class CotacaoPackage
    {
        [JsonPropertyName("price")]
        public string? Price { get; set; }

        [JsonPropertyName("discount")]
        public string? Discount { get; set; }

        [JsonPropertyName("format")]
        public string? Format { get; set; }

        [JsonPropertyName("weight")]
        public string? Weight { get; set; }

        [JsonPropertyName("insurance_value")]
        public string? InsuranceValue { get; set; }

        [JsonPropertyName("dimensions")]
        public Dimensions? Dimensions { get; set; }
    }
}