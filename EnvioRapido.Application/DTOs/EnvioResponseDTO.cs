using System;

namespace EnvioRapido.Application.DTOs
{
    public class FreteResponseDTO
    {
        public string ValorPAC { get; set; } = string.Empty;
        public string PrazoPAC { get; set; } = string.Empty;
        public string ValorSEDEX { get; set; } = string.Empty;
        public string PrazoSEDEX { get; set; } = string.Empty;
    }

    public class EnvioResponseDTO
    {
        public string NomeRemetente { get; set; } = string.Empty;
        public string? Endereco { get; set; }
        public string CepOrigem { get; set; } = string.Empty;
        public string CepDestino { get; set; } = string.Empty;
        public int LarguraCaixa { get; set; }
        public int AlturaCaixa { get; set; }
        public int ComprimentoCaixa { get; set; }
        public DateTime DataEnvio { get; set; }
        public int UsuarioId { get; set; }
        public FreteResponseDTO? Frete { get; set; }
    }
}
