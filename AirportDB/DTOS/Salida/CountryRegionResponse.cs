namespace AirportDB.DTOS.Salida
{
    public class CountryRegionResponse
    {
        public int Id { get; set; }
        public int CountryId { get; set; }
        public string Code { get; set; } = string.Empty;
        public string LocalCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int AirportsCount { get; set; }
    }
}
