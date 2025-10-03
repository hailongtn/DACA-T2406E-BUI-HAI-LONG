namespace ComicSystem.Models;

public class Customer
{
    public int Id { get; set; }
    public string FullName { get; set; } = default!;
    public string PhoneNumber { get; set; } = default!;
    public DateTime RegisterDate { get; set; }

    public List<Rental> Rentals { get; set; } = [];
}
