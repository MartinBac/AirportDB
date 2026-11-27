using AirportDB.Infrastructure.Data.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AirportDB.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class AirlineReviewsController : ControllerBase
    {
        private readonly AirportDbContext _context;

        public AirlineReviewsController(AirportDbContext context)
        {
            _context = context;
        }


        [HttpDelete("{id:int}")]
        public async Task<IActionResult> BorrarReview(int id)
        {

            var review = _context.AirlineReviews.Find(id);
            if (review==null)
            {
                return NotFound($"No existe una reseña con el Id {id}.");

            }

            var AspectosParaBorrar = _context.AirlineReviewAspects
                .Where(a => a.AirlineReviewId == id)
                .ToList();

            _context.AirlineReviewAspects.RemoveRange(AspectosParaBorrar);
            _context.AirlineReviews.Remove(review);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
