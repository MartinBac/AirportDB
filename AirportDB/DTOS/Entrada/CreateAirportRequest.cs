using System.ComponentModel.DataAnnotations;

namespace AirportDB.DTOS.Entrada
{
    public class CreateAirportRequest
    {
        [Required]
        public int CountryId { get; set; }    
        [Required]
        public string AirportCode { get; set; } = string.Empty;
        [Required]
        public byte Type { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string? City { get; set; }

        public bool ScheduledService { get; set; }
        public bool RunwayLighted { get; set; }
        public bool RunwayClosed { get; set; }
        public int RegionId { get; set; }
        public string? RegionCode { get; set; }
        public string? RegionLocalCode { get; set; }
        public string? RegionName { get; set; }


    }
}
