using FinanzApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FinanzApp.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }

    public DbSet<Transaction> Transactions { get; set; }

    public DbSet<Budget> Budgets { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Configuración de categorías.
        builder.Entity<Category>(entity =>
        {
            entity.Property(c => c.Name)
                .HasMaxLength(50)
                .IsRequired();

            entity.Property(c => c.Type)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Configuración de movimientos financieros.
        builder.Entity<Transaction>(entity =>
        {
            entity.Property(t => t.Amount)
                .HasPrecision(18, 2);

            // Fecha sin zona horaria: evita errores de PostgreSQL
            // al guardar fechas locales (DateTime.Today).
            entity.Property(t => t.Date)
                .HasColumnType("timestamp without time zone");

            entity.Property(t => t.Description)
                .HasMaxLength(250);

            entity.Property(t => t.Type)
                .HasMaxLength(20)
                .IsRequired();

            entity.HasOne(t => t.User)
                .WithMany()
                .HasForeignKey(t => t.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.Category)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(t => t.UserId);
            entity.HasIndex(t => t.Date);
        });

        // Configuración de presupuestos.
        builder.Entity<Budget>(entity =>
        {
            entity.Property(b => b.LimitAmount)
                .HasPrecision(18, 2);

            entity.Property(b => b.StartDate)
                .HasColumnType("timestamp without time zone");

            entity.Property(b => b.EndDate)
                .HasColumnType("timestamp without time zone");

            entity.HasOne(b => b.User)
                .WithMany()
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Category)
                .WithMany()
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(b => b.UserId);
        });
    }
}
