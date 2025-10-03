using Microsoft.EntityFrameworkCore;
using ComicSystem.Models;

namespace ComicSystem.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ComicBook> ComicBooks => Set<ComicBook>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Rental> Rentals => Set<Rental>();
    public DbSet<RentalDetail> RentalDetails => Set<RentalDetail>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<ComicBook>(e =>
        {
            e.Property(x => x.Title).HasMaxLength(200).IsRequired();
            e.Property(x => x.PricePerDay).HasPrecision(12, 2);
        });

        b.Entity<Customer>(e =>
        {
            e.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            e.Property(x => x.PhoneNumber).HasMaxLength(30).IsRequired();
        });

        b.Entity<Rental>(e =>
        {
            e.HasOne(x => x.Customer)
             .WithMany(x => x.Rentals)
             .HasForeignKey(x => x.CustomerId)
             .OnDelete(DeleteBehavior.Restrict);

            e.Property(x => x.RentalDate).IsRequired();
            e.Property(x => x.ReturnDate).IsRequired();
        });

        b.Entity<RentalDetail>(e =>
        {
            e.HasOne(x => x.Rental)
             .WithMany(x => x.Details)
             .HasForeignKey(x => x.RentalId)
             .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(x => x.ComicBook)
             .WithMany(x => x.RentalDetails)
             .HasForeignKey(x => x.ComicBookId)
             .OnDelete(DeleteBehavior.Restrict);

            e.Property(x => x.PricePerDay).HasPrecision(12, 2);
        });
    }
}
