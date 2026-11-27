namespace AirportDB.DTOS.Salida
{
    public class CreateAirportResponse
    {
        public int Id { get; set; }
        public string AirportCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public byte Type { get; set; }
        public int CountryId { get; set; }
        public int? RegionId { get; set; }
        public string? RegionCode { get; set; }
        public string? RegionName { get; set; }
    }
}
