using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace EnvioRapido.Domain.Models
{
    public class Additional
    {
        [JsonPropertyName("unit")]
        public AdditionalUnit? Unit { get; set; }
    }
}