namespace AirportDB.DTOS.Salida
{
    public class CountryDetailResponse
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public string? Continent { get; set; }

        public string? WikipediaLink { get; set; }
        public string? Keywords { get; set; }

        public List<CountryDetailRegionResponse> Regions { get; set; } = new();
        public List<AirportTypeSummaryResponse> AirportsByType { get; set; } = new();
        public List<AirlineNativeResponse> NativeAirlines { get; set; } = new();
    }
}
