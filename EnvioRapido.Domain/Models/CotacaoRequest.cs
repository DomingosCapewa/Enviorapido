using System.ComponentModel.DataAnnotations;


namespace EnvioRapido.Domain.Models
{
    public class CotacaoRequest
    {
         [Required]
            public string CepOrigem { get; set; } = string.Empty;

            [Required]
            public string CepDestino { get; set; } = string.Empty;

            public string? NomeRemetente { get; set; }
            public string? Endereco { get; set; }

            [Range(1, int.MaxValue)]
            public double LarguraCaixa { get; set; } = 1;

            [Range(1, int.MaxValue)]
            public double AlturaCaixa { get; set; } = 1;

            [Range(1, int.MaxValue)]
            public double ComprimentoCaixa { get; set; } = 1;
            
            public decimal Peso { get; set; } = 0.3m;
    }
}