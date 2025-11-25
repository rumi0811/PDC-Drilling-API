using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PDCDrillingAPI.Data;
using PDCDrillingAPI.Models;

namespace PDCDrillingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CrewsController : ControllerBase
    {
        private readonly PDCDbContext _context;

        public CrewsController(PDCDbContext context)
        {
            _context = context;
        }

        // GET: api/crews
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Crew>>> GetCrews()
        {
            var crews = await _context.Crews
                .Include(c => c.AssignedWell)
                .ToListAsync();
            
            return Ok(crews);
        }

        // GET: api/crews/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Crew>> GetCrew(int id)
        {
            var crew = await _context.Crews
                .Include(c => c.AssignedWell)
                .FirstOrDefaultAsync(c => c.CrewId == id);

            if (crew == null)
            {
                return NotFound(new { message = $"Crew with ID {id} not found" });
            }

            return Ok(crew);
        }

        // POST: api/crews
        [HttpPost]
        public async Task<ActionResult<Crew>> CreateCrew(Crew crew)
        {
            _context.Crews.Add(crew);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCrew), new { id = crew.CrewId }, crew);
        }

        // PUT: api/crews/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCrew(int id, Crew crew)
        {
            if (id != crew.CrewId)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            _context.Entry(crew).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await CrewExists(id))
                {
                    return NotFound(new { message = $"Crew with ID {id} not found" });
                }
                throw;
            }

            return Ok(new { message = "Crew updated successfully", crew });
        }

        // DELETE: api/crews/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCrew(int id)
        {
            var crew = await _context.Crews.FindAsync(id);
            
            if (crew == null)
            {
                return NotFound(new { message = $"Crew with ID {id} not found" });
            }

            _context.Crews.Remove(crew);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Crew deleted successfully" });
        }

        private async Task<bool> CrewExists(int id)
        {
            return await _context.Crews.AnyAsync(c => c.CrewId == id);
        }
    }
}