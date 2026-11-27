using AirportDB.DTOS.Entrada;
using AirportDB.DTOS.Salida;
using AirportDB.Infrastructure.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AirportDB.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AirportsController : ControllerBase
    {
        private readonly AirportDbContext _context;

        public AirportsController(AirportDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<ActionResult<CreateAirportResponse>> CrearAeropuerto(CreateAirportRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.AirportCode) || (string.IsNullOrWhiteSpace(request.Name)))
            {
                return BadRequest("AirportCode y Name son obligatorios");
            }


            var countryExists = await _context.Countries
                .AsNoTracking()
                .AnyAsync(c => c.Id == request.CountryId);

            if (!countryExists)
            {
                return NotFound($"No existe un país con el Id {request.CountryId}.");
            }


            Region? region = null;


            if (!string.IsNullOrWhiteSpace(request.RegionCode))

                region = await _context.Regions
                    .FirstOrDefaultAsync(r => r.Code == request.RegionCode);

            if (region == null)
            {



                string localCode;
                if (string.IsNullOrWhiteSpace(request.RegionLocalCode))
                {
                    localCode = request.RegionCode;
                }
                else
                {
                    localCode = request.RegionLocalCode;
                }

                string regionName;
                if (string.IsNullOrWhiteSpace(request.RegionName))
                {
                    regionName = request.RegionCode;
                }
                else
                {
                    regionName = request.RegionName;
                }

                region = new Region
                {
                    CountryId = request.CountryId,
                    Code = request.RegionCode,
                    LocalCode = localCode,
                    Name = regionName
                };

                _context.Regions.Add(region);
            }
            var airport = new Airport
            {
                CountryId = request.CountryId,
                Region = region,
                AirportCode = request.AirportCode,
                Type = request.Type,
                Name = request.Name,
                City = request.City,
                ScheduledService = request.ScheduledService,
                RunwayLighted = request.RunwayLighted,
                RunwayClosed = request.RunwayClosed


            };
            _context.Airports.Add(airport);
            _context.SaveChanges();
            var response = new CreateAirportResponse
            {
                Id = airport.Id,
                AirportCode = airport.AirportCode,
                Name = airport.Name,
                Type = airport.Type,
                CountryId = airport.CountryId,
                RegionId = airport.RegionId,
                RegionCode = region?.Code,
                RegionName = region?.Name
            };
            return StatusCode(StatusCodes.Status201Created, response);



        }
        
    }
}
