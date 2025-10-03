using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ComicSystem.Data;
using ComicSystem.Models;

namespace ComicSystem.Controllers;

public class ComicBooksController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index() =>
        View(await db.ComicBooks.AsNoTracking().ToListAsync());

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(ComicBook m)
    {
        if (!ModelState.IsValid) return View(m);
        db.ComicBooks.Add(m);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var m = await db.ComicBooks.FindAsync(id);
        return m is null ? NotFound() : View(m);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, ComicBook m)
    {
        if (id != m.Id) return BadRequest();
        if (!ModelState.IsValid) return View(m);
        db.Update(m);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var m = await db.ComicBooks.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return m is null ? NotFound() : View(m);
    }

    public async Task<IActionResult> Delete(int id)
    {
        var m = await db.ComicBooks.FindAsync(id);
        return m is null ? NotFound() : View(m);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var m = await db.ComicBooks.FindAsync(id);
        if (m is null) return NotFound();
        db.ComicBooks.Remove(m);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
