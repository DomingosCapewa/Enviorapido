
namespace EnvioRapido.Application.DTOs
{
    public class EnviosDTO
    {
        public string NomeRemetente { get; set; }
        public string Endereco { get; set; }
        public string CepOrigem { get; set; }
        public string CepDestino { get; set; }
        public double LarguraCaixa { get; set; }
        public double AlturaCaixa { get; set; } 
        public double ComprimentoCaixa { get; set; }
        public decimal Peso { get; set; } = 0.3m;
    }
}