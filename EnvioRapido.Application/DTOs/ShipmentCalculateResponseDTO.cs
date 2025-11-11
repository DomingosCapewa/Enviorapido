using System.Text.Json.Serialization;

namespace EnvioRapido.Application.DTOs
{
    public class ShipmentCalculateResponseDTO
    {
        public bool Success { get; set; }
        public string? ErrorCode { get; set; }
        public string? ErrorMessage { get; set; }
        public List<ShipmentOfferDTO>? Offers { get; set; }
    }

    public class ShipmentOfferDTO
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? CompanyName { get; set; }
        public decimal? Price { get; set; }
        public string? Currency { get; set; }
        public int? DeliveryTime { get; set; }
        public int? DeliveryRangeMin { get; set; }
        public int? DeliveryRangeMax { get; set; }
        public string? ServiceType { get; set; }
    }
}
