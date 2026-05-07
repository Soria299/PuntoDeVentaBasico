using Backend_PuntoVenta.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Backend_PuntoVenta.Infrastructure.Data
{
    public class PuntoVentaContext : DbContext
    {
        public PuntoVentaContext(DbContextOptions<PuntoVentaContext> options)
            : base(options)
        {
        }

        // ========
        // TABLAS
        // ========
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<DetalleFactura> DetalleFactura { get; set; }

        // =========================
        // CONFIGURACIÓN RELACIONES
        // =========================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // MAPEAR REAL DE LA BD

            modelBuilder.Entity<Producto>()
                .Property(p => p.CategoriaId)
                .HasColumnName("CATEGORIA_ID");

            modelBuilder.Entity<Factura>()
                .Property(f => f.ClienteId)
                .HasColumnName("CLIENTE_ID");

            modelBuilder.Entity<DetalleFactura>()
                .Property(d => d.ProductoId)
                .HasColumnName("PRODUCTO_ID");

            modelBuilder.Entity<DetalleFactura>()
                .Property(d => d.FacturaId)
                .HasColumnName("FACTURA_ID");

            // ============
            // RELACIONES
            // ============

            // FACTURA → CLIENTE
            modelBuilder.Entity<Factura>()
                .HasOne(f => f.Cliente)
                .WithMany()
                .HasForeignKey(f => f.ClienteId);

            // FACTURA → DETALLE
            modelBuilder.Entity<Factura>()
                .HasMany(f => f.Detalle)
                .WithOne()
                .HasForeignKey(d => d.FacturaId);

            // DETALLE → PRODUCTO
            modelBuilder.Entity<DetalleFactura>()
                .HasOne(d => d.Producto)
                .WithMany()
                .HasForeignKey(d => d.ProductoId);
        }
    }
}