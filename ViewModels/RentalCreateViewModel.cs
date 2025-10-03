using System.ComponentModel.DataAnnotations;

namespace ComicSystem.ViewModels;

public class RentalCreateViewModel
{
    [Required] public int CustomerId { get; set; }
    [Required, DataType(DataType.Date)] public DateTime RentalDate { get; set; } = DateTime.Today;
    [Required, DataType(DataType.Date)] public DateTime ReturnDate { get; set; } = DateTime.Today.AddDays(1);

    public List<RentalItemVM> Items { get; set; } = [ new() ];
}

public class RentalItemVM
{
    [Required] public int ComicBookId { get; set; }
    [Range(1, int.MaxValue)] public int Quantity { get; set; } = 1;
    [Range(0, double.MaxValue)] public decimal PricePerDay { get; set; }
}
