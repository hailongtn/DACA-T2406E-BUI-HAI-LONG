using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ComicSystem.Data;
using ComicSystem.Models;

namespace ComicSystem.Controllers;

public class CustomersController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.Customers.AsNoTracking().OrderByDescending(x => x.Id).ToListAsync());

    public IActionResult Register() => View(new Customer{ RegisterDate = DateTime.Now });

    [HttpPost]
    public async Task<IActionResult> Register(Customer m)
    {
        if (!ModelState.IsValid) return View(m);
        m.RegisterDate = DateTime.Now; // đảm bảo set khi submit
        db.Customers.Add(m);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}

