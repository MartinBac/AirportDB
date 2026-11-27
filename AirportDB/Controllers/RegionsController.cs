using AirportDB.DTOS.Entrada;
using AirportDB.Infrastructure.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AirportDB.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly AirportDbContext _context;

        public RegionsController(AirportDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateRegion([FromBody]CreateRegionRequest request)
        {
            var countryExists = await _context.Countries
                .AsNoTracking()
                .AnyAsync(c => c.Id == request.CountryId);

            if (!countryExists)
            {
                return NotFound($"No existe un país con el Id {request.CountryId}.");
            }

            var Region = new Region
            {
                CountryId = request.CountryId,
                Code = request.Code,
                LocalCode = request.LocalCode,
                Name = request.Name,
                Keywords = request.Keywords,
                WikipediaLink = request.WikipediaLink
            };
            _context.Regions.Add(Region);
            await _context.SaveChangesAsync();
            return StatusCode(StatusCodes.Status201Created, Region);

    


        }
    }
}
