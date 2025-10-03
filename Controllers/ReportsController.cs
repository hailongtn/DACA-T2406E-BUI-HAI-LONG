using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ComicSystem.Data;

namespace ComicSystem.Controllers;

public class ReportsController(AppDbContext db) : Controller
{
    public IActionResult Index(DateTime? start, DateTime? end) => View((start, end));

    [HttpGet]
    public async Task<IActionResult> RentalBetween(DateTime start, DateTime end)
    {
        if (end < start) return BadRequest("Invalid range");

        var q = from rd in db.RentalDetails
                join r in db.Rentals on rd.RentalId equals r.Id
                join c in db.Customers on r.CustomerId equals c.Id
                join b in db.ComicBooks on rd.ComicBookId equals b.Id
                where r.RentalDate >= start && r.RentalDate <= end
                orderby r.RentalDate
                select new ReportRow
                {
                    BookName = b.Title,
                    RentalDate = r.RentalDate,
                    ReturnDate = r.ReturnDate,
                    CustomerName = c.FullName,
                    Quantity = rd.Quantity
                };

        var data = await q.AsNoTracking().ToListAsync();
        return View("ReportList", data);
    }

    public class ReportRow
    {
        public string BookName { get; set; } = "";
        public DateTime RentalDate { get; set; }
        public DateTime ReturnDate { get; set; }
        public string CustomerName { get; set; } = "";
        public int Quantity { get; set; }
    }
}
