using Microsoft.EntityFrameworkCore;

namespace ECISportCenter.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<TipoUsuario> TiposUsuario { get; set; } = null!;
        public DbSet<Escenario> Escenarios { get; set; } = null!;
        public DbSet<Reserva> Reservas { get; set; } = null!;
        public DbSet<Pago> Pagos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 🔹 TipoUsuario
            modelBuilder.Entity<TipoUsuario>()
                .HasKey(t => t.IdTipoUsuario);

            modelBuilder.Entity<TipoUsuario>()
                .Property(t => t.Descripcion)
                .IsRequired()
                .HasMaxLength(50);

            // 🔹 Usuario
            modelBuilder.Entity<Usuario>()
                .HasKey(u => u.IdUsuario);

            modelBuilder.Entity<Usuario>()
                .Property(u => u.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Usuario>()
                .Property(u => u.Correo)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.TipoUsuario)
                .WithMany(t => t.Usuarios)
                .HasForeignKey(u => u.TipoUsuarioId);

            // 🔹 Escenario
            modelBuilder.Entity<Escenario>()
                .HasKey(e => e.IdEscenario);

            modelBuilder.Entity<Escenario>()
                .Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Escenario>()
                .Property(e => e.Tipo)
                .HasConversion<string>()
                .IsRequired();

            modelBuilder.Entity<Escenario>()
                .Property(e => e.Estado)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Escenario>()
                .Property(e => e.PrecioHora)
                .HasPrecision(10, 2);

            // 🔹 Reserva
            modelBuilder.Entity<Reserva>()
                .HasKey(r => r.IdReserva);

            modelBuilder.Entity<Reserva>()
                .Property(r => r.Estado)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Usuario)
                .WithMany(u => u.Reservas)
                .HasForeignKey(r => r.IdUsuario);

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Escenario)
                .WithMany(e => e.Reservas)
                .HasForeignKey(r => r.IdEscenario);

            // 🔹 Pago
            modelBuilder.Entity<Pago>()
                .HasKey(p => p.IdPago);

            modelBuilder.Entity<Pago>()
                .Property(p => p.MetodoPago)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Pago>()
                .Property(p => p.Estado)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Pago>()
                .Property(p => p.Monto)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Reserva)
                .WithOne(r => r.Pago)
                .HasForeignKey<Pago>(p => p.IdReserva);
        }
    }
}