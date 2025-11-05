using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EnvioRapido.Domain.Models
{
    public class AdditionalUnit
    {
        [JsonPropertyName("price")]
        public decimal? Price { get; set; }

        [JsonPropertyName("delivery")]
        public decimal? Delivery { get; set; }
    }
}