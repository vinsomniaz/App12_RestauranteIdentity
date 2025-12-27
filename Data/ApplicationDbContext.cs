using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using App12_RestauranteIdentity.Models;

namespace App12_RestauranteIdentity.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Plato> Platos { get; set; }
        public DbSet<Venta> Ventas { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Plato>()
                .Property(p => p.Precio)
                .HasPrecision(18, 2);

            builder.Entity<Venta>()
                .Property(v => v.Total)
                .HasPrecision(18, 2);

            builder.Entity<Venta>()
                .HasOne(v => v.Plato)
                .WithMany()
                .HasForeignKey(v => v.PlatoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
