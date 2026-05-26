using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ECISportCenter.Models;

namespace ECISportCenter.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReservasController(AppDbContext context)
        {
            _context = context;
        }

        // 🔍 TODAS
        [HttpGet]
        public async Task<IActionResult> GetReservas()
        {
            var reservas = await _context.Reservas
                .Include(r => r.Escenario)
                .Include(r => r.Usuario)
                .Select(r => new
                {
                    r.IdReserva,
                    r.CodigoReserva,
                    r.Fecha,
                    r.HoraInicio,
                    r.HoraFin,
                    r.Estado,
                    r.IdUsuario,
                    r.IdEscenario,
                    NombreUsuario = r.Usuario != null ? r.Usuario.Nombre : "",
                    NombreEscenario = r.Escenario != null ? r.Escenario.Nombre : ""
                })
                .ToListAsync();

            return Ok(reservas);
        }

        // 🔍 POR ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReserva(int id)
        {
            var reserva = await _context.Reservas
                .Where(r => r.IdReserva == id)
                .Select(r => new
                {
                    r.IdReserva,
                    r.CodigoReserva,
                    r.Fecha,
                    r.HoraInicio,
                    r.HoraFin,
                    r.Estado,
                    r.IdEscenario,
                    r.IdUsuario,
                    r.MetodoPago,
                    NombreEscenario = r.Escenario != null ? r.Escenario.Nombre : ""
                })
                .FirstOrDefaultAsync();

            if (reserva == null) return NotFound();

            return Ok(reserva);
        }

        // 🔥 RESERVAS POR USUARIO (CON ESCENARIO)
        [HttpGet("usuario/{id}")]
        public async Task<IActionResult> GetReservasPorUsuario(int id)
        {
            var reservas = await _context.Reservas
                .Include(r => r.Escenario)
                .Where(r => r.IdUsuario == id)
                .Select(r => new
                {
                    r.IdReserva,
                    r.Fecha,
                    r.HoraInicio,
                    r.HoraFin,
                    r.Estado,
                    r.MetodoPago,
                    r.IdEscenario,
                    Precio = r.Escenario != null ? r.Escenario.PrecioHora : 0,
                    NombreEscenario = r.Escenario != null ? r.Escenario.Nombre : ""
                })
                .ToListAsync();

            return Ok(reservas);
        }

        // 🔥 ESCENARIOS DISPONIBLES (EL ARREGLO REAL)
        [HttpGet("disponibles")]
        public async Task<IActionResult> GetDisponibles(
    DateTime fecha,
    TimeSpan horaInicio,
    TimeSpan horaFin)
        {
            var ocupados = await _context.Reservas
                .Where(r =>
                    r.Fecha.Date == fecha.Date &&
                    r.HoraInicio < horaFin &&
                    r.HoraFin > horaInicio &&
                    r.Estado != "Cancelada" // 🔥 SOLO bloquea si NO está cancelada
                )
                .Select(r => r.IdEscenario)
                .ToListAsync();

            var disponibles = await _context.Escenarios
                .Where(e => !ocupados.Contains(e.IdEscenario))
                .ToListAsync();

            return Ok(disponibles);
        }

        // ➕ CREAR
        [HttpPost]
        public async Task<ActionResult<Reserva>> PostReserva(Reserva reserva)
        {
            if (reserva.HoraInicio >= reserva.HoraFin)
                return BadRequest("La hora de inicio debe ser menor que la hora fin");

            // 🔥 VALIDAR FECHA/HORA PASADA
            var fechaHoraReserva = reserva.Fecha.Date + reserva.HoraInicio;
            if (fechaHoraReserva < DateTime.Now)
                return BadRequest("No puedes reservar en una fecha u hora pasada");

            // 🔥 SOLO BLOQUEA SI NO ES CANCELADA
            var reservas = await _context.Reservas
                .Where(r =>
                    r.IdEscenario == reserva.IdEscenario &&
                    r.Fecha.Date == reserva.Fecha.Date &&
                    r.Estado != "Cancelada"
                )
                .ToListAsync();

            var existe = reservas.Any(r =>
                reserva.HoraInicio < r.HoraFin &&
                reserva.HoraFin > r.HoraInicio
            );

            if (existe)
                return BadRequest("Ya existe una reserva en ese horario");

            var count = await _context.Reservas.CountAsync() + 1;

            reserva.CodigoReserva = $"RES-{DateTime.Now.Year}-{count:D3}";
            reserva.Estado = "Pendiente";

            _context.Reservas.Add(reserva);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetReserva), new { id = reserva.IdReserva }, reserva);
        }

        // ✏️ UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReserva(int id, Reserva data)
        {
            var reserva = await _context.Reservas.FindAsync(id);

            if (reserva == null)
                return NotFound();

            // 🔥 SOLO CAMBIAR ESTADO (CLAVE)
            reserva.Estado = data.Estado;

            // opcional (por si pagas después)
            if (!string.IsNullOrEmpty(data.MetodoPago))
                reserva.MetodoPago = data.MetodoPago;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ❌ DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReserva(int id)
        {
            var reserva = await _context.Reservas.FindAsync(id);
            if (reserva == null) return NotFound();

            _context.Reservas.Remove(reserva);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}