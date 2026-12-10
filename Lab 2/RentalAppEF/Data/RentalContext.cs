using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RentalAppEF.Entities;

namespace RentalAppEF.Data;

public class RentalContext : DbContext
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Rental> Rentals => Set<Rental>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(ReadConnectionString());
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(c => c.ClientId);
            entity.Property(c => c.LastName).IsRequired().HasMaxLength(50);
            entity.Property(c => c.FirstName).IsRequired().HasMaxLength(50);
            entity.Property(c => c.MiddleName).IsRequired().HasMaxLength(50);
            entity.Property(c => c.PassportSeries).IsRequired().HasMaxLength(2);
            entity.Property(c => c.PassportNumber).IsRequired().HasMaxLength(6);
            entity.Property(c => c.City).IsRequired().HasMaxLength(50);
            entity.Property(c => c.StreetAddress).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Phone).IsRequired().HasMaxLength(13);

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
            entity.HasKey(p => p.ProductId);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(100);
            entity.Property(p => p.Description).IsRequired().HasMaxLength(300);
            entity.HasIndex(p => p.Name).IsUnique();

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Products_Price", "CAST(\"Price\" AS REAL) > 0");
                t.HasCheckConstraint("CK_Products_DailyRate", "CAST(\"DailyRate\" AS REAL) > 0");
            });
        });

        modelBuilder.Entity<Rental>(entity =>
        {
            entity.HasKey(r => r.RentalId);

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

    private static string ReadConnectionString()
    {
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
        using var document = JsonDocument.Parse(json);
        return document.RootElement.GetProperty("ConnectionString").GetString()!;
    }
}
