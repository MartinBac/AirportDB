using AirportDB.DTOS.Entrada;
using AirportDB.Infrastructure.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace AirportDB.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AircraftsController : ControllerBase
    {
        private readonly AirportDbContext _context;

        public AircraftsController(AirportDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CrearAeronave(CreateAircraftRequest request)
        {
            var Aeronave = new Aircraft
            {
                Iatacode = request.Iatacode,
                Name = request.Name

            };

            _context.Aircrafts.Add(Aeronave);
            await _context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status201Created, Aeronave);
        }

            
    }
}
