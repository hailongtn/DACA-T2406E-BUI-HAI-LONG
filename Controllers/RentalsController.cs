using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ComicSystem.Data;
using ComicSystem.Models;
using ComicSystem.ViewModels;

namespace ComicSystem.Controllers;

public class RentalsController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Create()
    {
        await LoadLookups();
        return View(new RentalCreateViewModel());
    }

    [HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create(RentalCreateViewModel vm)
{
    await LoadLookups();

    if (!ModelState.IsValid) return View(vm);
    if (vm.ReturnDate <= vm.RentalDate)
    {
        ModelState.AddModelError("", "Return date phải sau Rental date.");
        return View(vm);
    }

    // Lấy sách và tồn kho
    var bookIds = vm.Items.Select(i => i.ComicBookId).Distinct().ToList();
    var books = await db.ComicBooks
                        .Where(b => bookIds.Contains(b.Id))
                        .ToDictionaryAsync(b => b.Id);

    // Kiểm tra hợp lệ + tồn kho
    for (int k = 0; k < vm.Items.Count; k++)
    {
        var it = vm.Items[k];
        if (!books.TryGetValue(it.ComicBookId, out var b))
        {
            ModelState.AddModelError($"Items[{k}].ComicBookId", "Sách không tồn tại.");
            return View(vm);
        }
        if (it.Quantity < 1)
        {
            ModelState.AddModelError($"Items[{k}].Quantity", "Số lượng phải ≥ 1.");
            return View(vm);
        }
        if (it.Quantity > b.StockQuantity)
        {
            ModelState.AddModelError($"Items[{k}].Quantity", $"Không đủ tồn kho ({b.StockQuantity}).");
            return View(vm);
        }
    }

    // Tạo rental - GIÁ LẤY TỪ DB
    var rental = new Rental
    {
        CustomerId = vm.CustomerId,
        RentalDate = vm.RentalDate,
        ReturnDate = vm.ReturnDate,
        Details = vm.Items.Select(i => new RentalDetail
        {
            ComicBookId = i.ComicBookId,
            Quantity    = i.Quantity,
            PricePerDay = books[i.ComicBookId].PricePerDay
        }).ToList()
    };

    // Trừ kho
    foreach (var d in rental.Details)
        books[d.ComicBookId].StockQuantity -= d.Quantity;

    db.Rentals.Add(rental);
    await db.SaveChangesAsync();

    return RedirectToAction(nameof(Summary), new { id = rental.Id });
}

    public async Task<IActionResult> Summary(int id)
    {
        var r = await db.Rentals
            .Include(x => x.Customer)
            .Include(x => x.Details).ThenInclude(d => d.ComicBook)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

        return r is null ? NotFound() : View(r);
    }

    private async Task LoadLookups()
    {
        ViewBag.Customers = new SelectList(
            await db.Customers.AsNoTracking().ToListAsync(), "Id", "FullName");

        var books = await db.ComicBooks
            .AsNoTracking()
            .Select(b => new { b.Id, b.Title, b.PricePerDay })
            .ToListAsync();

        ViewBag.Books = books;
    }
}
