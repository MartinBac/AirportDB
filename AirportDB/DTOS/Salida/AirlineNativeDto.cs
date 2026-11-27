namespace AirportDB.DTOS.Salida
{
    public class AirlineNativeResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }= string.Empty;
        public string? IataCode { get; set; }
        public string? IcaoCode { get; set; }
    }
}
