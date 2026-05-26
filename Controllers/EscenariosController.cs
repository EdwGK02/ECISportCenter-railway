using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECISportCenter.Models;
namespace ECISportCenter.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EscenariosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public EscenariosController(AppDbContext context)
        {
            _context = context;
        }
        // GET: api/Escenarios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Escenario>>> GetEscenarios()
        {
            return await _context.Escenarios.ToListAsync();
        }
        // GET: api/Escenarios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Escenario>> GetEscenario(int id)
        {
            var escenario = await _context.Escenarios.FindAsync(id);
            if (escenario == null)
            {
                return NotFound();
            }
            return escenario;
        }
        // PUT: api/Escenarios/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEscenario(int id, Escenario escenario)
        {
            if (id != escenario.IdEscenario)
            {
                return BadRequest();
            }
            _context.Entry(escenario).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EscenarioExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return NoContent();
        }
        // POST: api/Escenarios
        [HttpPost]
        public async Task<ActionResult<Escenario>> PostEscenario(Escenario escenario)
        {
            _context.Escenarios.Add(escenario);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetEscenario", new { id = escenario.IdEscenario }, escenario);
        }
        // DELETE: api/Escenarios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEscenario(int id)
        {
            var escenario = await _context.Escenarios.FindAsync(id);
            if (escenario == null)
            {
                return NotFound();
            }
            _context.Escenarios.Remove(escenario);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        private bool EscenarioExists(int id)
        {
            return _context.Escenarios.Any(e => e.IdEscenario == id);
        }
    }
}
