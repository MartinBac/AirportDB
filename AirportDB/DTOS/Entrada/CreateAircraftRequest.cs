using System.ComponentModel.DataAnnotations;

namespace AirportDB.DTOS.Entrada
{
    public class CreateAircraftRequest
    {
        [Required]
        public string? Iatacode { get; set; }
        [Required]
        public string? Name { get; set; }
    }
}
