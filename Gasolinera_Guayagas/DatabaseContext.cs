using Microsoft.EntityFrameworkCore;
using Gasolinera_Guayagas.Models;
using System;

namespace Gasolinera_Guayagas
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext() { }

        public DatabaseContext(DbContextOptions<DatabaseContext> options)
            : base(options) { }

        // ===================== DBSETS =====================
        public DbSet<Usuario> Usuarios { get; set; } = null!;
        public DbSet<Empleado> Empleados { get; set; } = null!;
        public DbSet<Cliente> Clientes { get; set; } = null!;
        public DbSet<Combustible> Combustibles { get; set; } = null!;
        public DbSet<ProductoAdicional> ProductosAdicionales { get; set; } = null!;
        public DbSet<Venta> Ventas { get; set; } = null!;
        public DbSet<VentaProductoAdicional> VentaProductosAdicionales { get; set; } = null!;
        public DbSet<MetodoPago> MetodosPago { get; set; } = null!;

        // ===================== MYSQL =====================
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql(
                    "server=localhost;port=3306;database=gasolinera_guayagas;user=root;password=110621;",
                    new MySqlServerVersion(new Version(8, 0, 0))
                );
            }
        }

        // ===================== MODELOS =====================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ===================== USUARIO ↔ EMPLEADO =====================
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Empleado)
                .WithOne(e => e.Usuario)
                .HasForeignKey<Usuario>(u => u.EmpleadoId)
                .OnDelete(DeleteBehavior.Cascade);

            // ===================== VENTA =====================
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Cliente)
                .WithMany(c => c.Ventas)
                .HasForeignKey(v => v.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Empleado)
                .WithMany(e => e.Ventas)
                .HasForeignKey(v => v.EmpleadoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Combustible)
                .WithMany(c => c.Ventas)
                .HasForeignKey(v => v.CombustibleId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===================== VENTA ↔ PRODUCTOS ADICIONALES =====================
            modelBuilder.Entity<VentaProductoAdicional>()
               .HasOne(vpa => vpa.Venta)
               .WithMany(v => v.VentaProductosAdicionales)
               .HasForeignKey(vpa => vpa.VentaId)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<VentaProductoAdicional>()
                .HasOne(vpa => vpa.ProductoAdicional)
                .WithMany()
                .HasForeignKey(vpa => vpa.ProductoAdicionalId)
                .OnDelete(DeleteBehavior.Restrict);

            // ===================== DECIMALES =====================
            modelBuilder.Entity<Combustible>()
                .Property(c => c.PrecioGalon)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Combustible>()
                .Property(c => c.ExistenciaGalones)
                .HasPrecision(10, 2);

            modelBuilder.Entity<ProductoAdicional>()
                .Property(p => p.Precio)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Venta>()
                .Property(v => v.Galones)
                .HasPrecision(10, 2);

            modelBuilder.Entity<Venta>()
                .Property(v => v.Total)
                .HasPrecision(10, 2);

            modelBuilder.Entity<VentaProductoAdicional>()
                .Property(vpa => vpa.PrecioUnitario)
                .HasPrecision(10, 2);

            modelBuilder.Entity<VentaProductoAdicional>()
                .Property(vpa => vpa.Cantidad)
                .HasPrecision(10, 2);
        }
    }
}
