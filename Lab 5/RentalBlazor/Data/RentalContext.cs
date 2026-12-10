using Microsoft.EntityFrameworkCore;
using RentalBlazor.Models;

namespace RentalBlazor.Data;

public class RentalContext : DbContext
{
    public RentalContext(DbContextOptions<RentalContext> options) : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Rental> Rentals => Set<Rental>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasIndex(c => new { c.PassportSeries, c.PassportNumber }).IsUnique();
            entity.HasIndex(c => c.Phone).IsUnique();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Clients_PassportNumber",
                    "length(\"PassportNumber\") = 6 AND \"PassportNumber\" NOT GLOB '*[^0-9]*'");
                t.HasCheckConstraint("CK_Clients_Phone",
                    "\"Phone\" GLOB '+380[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
            });
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasIndex(p => p.Name).IsUnique();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Products_Price", "CAST(\"Price\" AS REAL) > 0");
                t.HasCheckConstraint("CK_Products_DailyRate", "CAST(\"DailyRate\" AS REAL) > 0");
            });
        });

        modelBuilder.Entity<Rental>(entity =>
        {
            entity.HasOne(r => r.Client)
                .WithMany(c => c.Rentals)
                .HasForeignKey(r => r.ClientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(r => r.Product)
                .WithMany(p => p.Rentals)
                .HasForeignKey(r => r.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t => t.HasCheckConstraint("CK_Rentals_Dates",
                "\"ReturnDate\" IS NULL OR \"ReturnDate\" >= \"IssueDate\""));
        });

        SeedData.Apply(modelBuilder);
    }
}
