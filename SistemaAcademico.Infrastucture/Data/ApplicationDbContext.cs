using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SistemaAcademico.Infrastucture.Data
{
    public class ApplicationDbContext : IdentityDbContext<Usuario>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Gasto> Gastos { get; set; }
        public DbSet<Detalle> Detalles { get; set; }
        public DbSet<Categoria> Categorias { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

//================
            // CONFIGURACIÓN CATEGORIA
        // ============================
            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.HasKey(c => c.IdCat);
                entity.Property(c => c.IdCat).ValueGeneratedOnAdd();

                entity.Property(c => c.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);
            });

            // ============================
            // CONFIGURACIÓN GASTO
            // ============================
            modelBuilder.Entity<Gasto>(entity =>
            {
                entity.HasKey(g => g.IdGasto);
                entity.Property(g => g.IdGasto).ValueGeneratedOnAdd();

                entity.Property(g => g.TotalGeneral)
                    .HasColumnType("numeric(10,2)");

                entity.Property(g => g.Fecha)
                    .IsRequired();

               
            });

            // ============================
            // CONFIGURACIÓN DETALLE
            // ============================
            modelBuilder.Entity<Detalle>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Id).ValueGeneratedOnAdd();

                entity.Property(d => d.Monto)
                    .IsRequired()
                    .HasColumnType("numeric(10,2)");

                entity.Property(d => d.Descripcion)
                    .HasMaxLength(255);

                // Relación Detalle -> Gasto
                entity.HasOne(d => d.Gasto)
                    .WithMany(g => g.Detalles)
                    .HasForeignKey(d => d.IdGasto)
                    .OnDelete(DeleteBehavior.Cascade)
                    .IsRequired();

                // Relación Detalle -> Categoria
                entity.HasOne(d => d.Categoria)
                    .WithMany(c => c.Detalles)
                    .HasForeignKey(d => d.IdCat)
                    .OnDelete(DeleteBehavior.Restrict)
                    .IsRequired();
            });
        }
    }
  
}