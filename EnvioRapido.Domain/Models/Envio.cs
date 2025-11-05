using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EnvioRapido.Domain.Models
{
    public class Envio
    {
        public int Id { get; set; }
        public string NomeRemetente { get; set; } = string.Empty;
        public string Endereco { get; set; } = string.Empty;
        public string CepOrigem { get; set; } = string.Empty;
        public string CepDestino { get; set; } = string.Empty;
        public int LarguraCaixa { get; set; }
        public int AlturaCaixa { get; set; }
        public int ComprimentoCaixa { get; set; }
        public DateTime DataEnvio { get; set; } = DateTime.UtcNow;
        public int UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;
        public int FreteId { get; set; }
        public Frete Frete { get; set; } = null!;

      
    }
}