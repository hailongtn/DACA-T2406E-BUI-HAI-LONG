using ComicSystem.Models;

namespace ComicSystem.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (!db.ComicBooks.Any())
        {
            db.ComicBooks.AddRange(
                new ComicBook
                {
                    Title = "Conan",
                    Author = "Gosho Aoyama",
                    Category = "Detective",
                    PricePerDay = 1.5m,
                    StockQuantity = 10
                },
                new ComicBook
                {
                    Title = "Doraemon",
                    Author = "Fujiko F. Fujio",
                    Category = "Kids",
                    PricePerDay = 1.2m,
                    StockQuantity = 20
                }
            );
        }

        if (!db.Customers.Any())
        {
            db.Customers.AddRange(
                new Customer
                {
                    FullName = "Nguyen Hung",
                    PhoneNumber = "0900000001",
                    RegisterDate = DateTime.Now
                },
                new Customer
                {
                    FullName = "Tran Lan",
                    PhoneNumber = "0900000002",
                    RegisterDate = DateTime.Now
                }
            );
        }

        await db.SaveChangesAsync();
    }
}
