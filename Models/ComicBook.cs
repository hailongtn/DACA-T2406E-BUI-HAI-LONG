namespace ComicSystem.Models;

public class ComicBook
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Author { get; set; }
    public string? Category { get; set; }
    public decimal PricePerDay { get; set; }
    public int StockQuantity { get; set; }

    public List<RentalDetail> RentalDetails { get; set; } = [];
}
