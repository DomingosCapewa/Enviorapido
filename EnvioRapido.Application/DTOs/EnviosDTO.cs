
namespace EnvioRapido.Application.DTOs
{
    public class EnviosDTO
    {
        public string NomeRemetente { get; set; } = string.Empty;
        public string? Endereco { get; set; }

        public string CepOrigem { get; set; } = string.Empty;

        public string CepDestino { get; set; } = string.Empty;

        public double LarguraCaixa { get; set; }

        public double AlturaCaixa { get; set; }

        public double ComprimentoCaixa { get; set; }

        public decimal Peso { get; set; } = 0.3m;
    }
}