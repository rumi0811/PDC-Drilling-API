using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PDCDrillingAPI.Data;
using PDCDrillingAPI.Models;

namespace PDCDrillingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WellsController : ControllerBase
    {
        private readonly PDCDbContext _context;

        public WellsController(PDCDbContext context)
        {
            _context = context;
        }

        // GET: api/wells
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Well>>> GetWells()
        {
            var wells = await _context.Wells
                .Include(w => w.Rig)
                .Include(w => w.Crews)
                .ToListAsync();
            
            return Ok(wells);
        }

        // GET: api/wells/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Well>> GetWell(int id)
        {
            var well = await _context.Wells
                .Include(w => w.Rig)
                .Include(w => w.Crews)
                .FirstOrDefaultAsync(w => w.WellId == id);

            if (well == null)
            {
                return NotFound(new { message = $"Well with ID {id} not found" });
            }

            return Ok(well);
        }

        // POST: api/wells
        [HttpPost]
        public async Task<ActionResult<Well>> CreateWell(Well well)
        {
            _context.Wells.Add(well);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetWell), new { id = well.WellId }, well);
        }

        // PUT: api/wells/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateWell(int id, Well well)
        {
            if (id != well.WellId)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            _context.Entry(well).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await WellExists(id))
                {
                    return NotFound(new { message = $"Well with ID {id} not found" });
                }
                throw;
            }

            return Ok(new { message = "Well updated successfully", well });
        }

        // DELETE: api/wells/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWell(int id)
        {
            var well = await _context.Wells.FindAsync(id);
            
            if (well == null)
            {
                return NotFound(new { message = $"Well with ID {id} not found" });
            }

            _context.Wells.Remove(well);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Well deleted successfully" });
        }

        private async Task<bool> WellExists(int id)
        {
            return await _context.Wells.AnyAsync(w => w.WellId == id);
        }
    }
}