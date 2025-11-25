using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PDCDrillingAPI.Data;
using PDCDrillingAPI.Models;

namespace PDCDrillingAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RigsController : ControllerBase
    {
        private readonly PDCDbContext _context;

        public RigsController(PDCDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Rig>>> GetRigs()
        {
            var rigs = await _context.Rigs
                .Include(r => r.Wells) 
                .ToListAsync();
            
            return Ok(rigs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Rig>> GetRig(int id)
        {
            var rig = await _context.Rigs
                .Include(r => r.Wells)
                .FirstOrDefaultAsync(r => r.RigId == id);

            if (rig == null)
            {
                return NotFound(new { message = $"Rig with ID {id} not found" });
            }

            return Ok(rig);
        }

        [HttpPost]
        public async Task<ActionResult<Rig>> CreateRig(Rig rig)
        {
            _context.Rigs.Add(rig);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetRig), new { id = rig.RigId }, rig);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRig(int id, Rig rig)
        {
            if (id != rig.RigId)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            _context.Entry(rig).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await RigExists(id))
                {
                    return NotFound(new { message = $"Rig with ID {id} not found" });
                }
                throw;
            }

            return Ok(new { message = "Rig updated successfully", rig });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRig(int id)
        {
            var rig = await _context.Rigs.FindAsync(id);
            
            if (rig == null)
            {
                return NotFound(new { message = $"Rig with ID {id} not found" });
            }

            _context.Rigs.Remove(rig);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Rig deleted successfully" });
        }

        private async Task<bool> RigExists(int id)
        {
            return await _context.Rigs.AnyAsync(r => r.RigId == id);
        }
    }
}