

namespace EnvioRapido.Domain.Models
{
    public class Frete
    {
        public int Id { get; set; }
        public decimal ValorPAC { get; init; }
        public int PrazoPAC { get; set; }
        public decimal ValorSEDEX { get; init; }
        public int PrazoSEDEX { get; set; }


    }
}