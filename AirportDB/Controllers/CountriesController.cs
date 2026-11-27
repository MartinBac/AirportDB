using AirportDB.DTOS.Salida;
using AirportDB.Infrastructure.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AirportDB.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CountriesController : ControllerBase
    {
        private readonly AirportDbContext _context;

        public CountriesController(AirportDbContext context)
        {
            _context = context;
        }
       
        // Endpoint de Nivel Intermedio 
        [HttpGet("{countryId:int}/regions")]
        public async Task<ActionResult<List<CountryRegionResponse>>> RegionesPorPais(int countryId)
        {
            var countryExists = await _context.Countries
                 .AsNoTracking()
                 .AnyAsync(c => c.Id == countryId);

            if (!countryExists)
            {
                return NotFound($"No existe un país con el Id {countryId}.");
            }


            var regions = await _context.Regions
                .AsNoTracking()
             .Where(r => r.CountryId == countryId)
       .Select(r => new CountryRegionResponse
       {
           Id = r.Id,
           CountryId = r.CountryId,
           Code = r.Code,
           LocalCode = r.LocalCode,
           Name = r.Name,
           AirportsCount = _context.Airports.Count(a => a.RegionId == r.Id)

       })
       .ToListAsync();

            return Ok(regions);

        }


        //Endpoint de Nivel Avanzado

        [HttpGet("{id:int}")]
       
      public async Task<ActionResult<CountryDetailResponse>> PaisPorId(int id)
        {
            var country = _context.Countries.Find(id);

            if (country == null)
            {
                return NotFound($"No existe un país con el Id {id}.");
            }

            var Regions = await _context.Regions
                .Where(r => r.CountryId == id)
                .Select(r => new CountryDetailRegionResponse
                {
                    Id = r.Id,
                    Code = r.Code,
                    LocalCode = r.LocalCode,
                    Name = r.Name
                })
                .ToListAsync();

            var AirportType = await _context.Airports
                .Where(a => a.CountryId == id)
                .GroupBy(a => a.Type)
                .Select(grupo => new AirportTypeSummaryResponse
                {
                    Type = grupo.Key.ToString(),
                    Count = grupo.Count()
                })
                .ToListAsync();

            var AirlinesNatives = await _context.AirlineCountries
                .Where(ac => ac.CountryId == id && ac.Airline != null)
                .Select(ac => new AirlineNativeResponse
                {
                    Id = ac.Id,
                    Name = ac.Airline.Name,
                    IataCode = ac.Airline.Iatacode,
                    IcaoCode = ac.Airline.Icaocode


                })
                .ToListAsync();

            var Response = new CountryDetailResponse
            {
                Id = country.Id,
                Code = country.Code,
                Name = country.Name,
                Continent = country.Continent,
                WikipediaLink = country.WikipediaLink,
                Keywords = country.Keywords,
                Regions = Regions,
                AirportsByType = AirportType,
                NativeAirlines = AirlinesNatives,

            };
            return Response;
           

            




        }
    }
}

