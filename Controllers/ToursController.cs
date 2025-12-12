using Microsoft.AspNetCore.Mvc;
using Lab5WebAPI.Models;
using Lab5WebAPI.Repositories;

namespace Lab5WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ToursController : ControllerBase
    {
        private readonly ITourRepository _repo;

        public ToursController(ITourRepository repo)
        {
            _repo = repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _repo.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var tour = await _repo.GetByIdAsync(id);
            return tour == null ? NotFound() : Ok(tour);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Tour tour)
        {
            await _repo.AddAsync(tour);
            return CreatedAtAction(nameof(Get), new { id = tour.Id }, tour);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Tour tour)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return NotFound();

            existing.Title = tour.Title;
            existing.Price = tour.Price;
            existing.DurationDays = tour.DurationDays;

            await _repo.UpdateAsync(existing);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var t = await _repo.GetByIdAsync(id);
            if (t == null) return NotFound();

            await _repo.DeleteAsync(t);
            return NoContent();
        }
    }
}
