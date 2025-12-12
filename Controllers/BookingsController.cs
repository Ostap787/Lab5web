using Microsoft.AspNetCore.Mvc;
using Lab5WebAPI.Models;
using Lab5WebAPI.Repositories;

namespace Lab5WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingRepository _repo;

        public BookingsController(IBookingRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _repo.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var booking = await _repo.GetByIdAsync(id);
            return booking == null ? NotFound() : Ok(booking);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Booking booking)
        {
            booking.Date = DateTime.UtcNow;
            await _repo.AddAsync(booking);
            return CreatedAtAction(nameof(Get), new { id = booking.Id }, booking);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var b = await _repo.GetByIdAsync(id);
            if (b == null) return NotFound();

            await _repo.DeleteAsync(b);
            return NoContent();
        }
    }
}
