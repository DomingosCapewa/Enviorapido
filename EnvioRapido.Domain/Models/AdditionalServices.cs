using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EnvioRapido.Domain.Models
{
    public class AdditionalServices
    {
         [JsonPropertyName("receipt")]
        public bool? Receipt { get; set; }

        [JsonPropertyName("own_hand")]
        public bool? OwnHand { get; set; }

        [JsonPropertyName("collect")]
        public bool? Collect { get; set; }
    }
}