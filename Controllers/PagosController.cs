using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECISportCenter.Models;

namespace ECISportCenter.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PagosController(AppDbContext context)
        {
            _context = context;
        }
        // GET
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Pago>>> GetPagos()
        {
            return await _context.Pagos.ToListAsync();
        }
        // GET by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Pago>> GetPago(int id)
        {
            var pago = await _context.Pagos.FindAsync(id);
            if (pago == null) return NotFound();
            return pago;
        }
        [HttpGet("fecha")]
        public async Task<IActionResult> GetPagosPorFecha(DateTime fecha)
        {
            var pagos = await _context.Pagos
                .Where(p => p.FechaPago.Date == fecha.Date)
                .ToListAsync();
            return Ok(pagos);
        }
        // POST
        [HttpPost]
        public async Task<ActionResult<Pago>> PostPago(Pago pago)
        {
            var reserva = await _context.Reservas
                .Include(r => r.Escenario)
                .FirstOrDefaultAsync(r => r.IdReserva == pago.IdReserva);
            if (reserva == null)
                return BadRequest("La reserva no existe");
            if (reserva.Escenario == null)
                return BadRequest("El escenario no existe");
            var horas = (reserva.HoraFin - reserva.HoraInicio).TotalHours;
            pago.Monto = (decimal)horas * reserva.Escenario.PrecioHora;
            reserva.Estado = "Pagada";
            _context.Pagos.Add(pago);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetPago", new { id = pago.IdPago }, pago);
        }
        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPago(int id, Pago pago)
        {
            if (id != pago.IdPago) return BadRequest();
            _context.Entry(pago).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PagoExists(id)) return NotFound();
                else throw;
            }
            return NoContent();
        }
        // DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePago(int id)
        {
            var pago = await _context.Pagos.FindAsync(id);
            if (pago == null) return NotFound();
            _context.Pagos.Remove(pago);
            await _context.SaveChangesAsync();
            return NoContent();
        }
        private bool PagoExists(int id)
        {
            return _context.Pagos.Any(e => e.IdPago == id);
        }
    }
}