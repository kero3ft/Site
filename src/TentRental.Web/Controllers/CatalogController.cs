using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TentRental.Web.Data;

namespace TentRental.Web.Controllers;

public class CatalogController : Controller
{
    private readonly AppDbContext _db;

    public CatalogController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? category)
    {
        var tentsQuery = _db.Tents.Include(t => t.Category).Where(t => t.IsAvailable);
        if (!string.IsNullOrWhiteSpace(category))
        {
            tentsQuery = tentsQuery.Where(t => t.Category!.Slug == category);
        }

        var vm = new Models.ViewModels.CatalogIndexVm
        {
            Tents = await tentsQuery.OrderByDescending(t => t.IsFeatured).ThenBy(t => t.DailyRate).ToListAsync(),
            Categories = await _db.Categories.OrderBy(c => c.Id).ToListAsync(),
            SelectedSlug = category
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int id)
    {
        var tent = await _db.Tents.Include(t => t.Category).FirstOrDefaultAsync(t => t.Id == id);
        if (tent is null)
        {
            return NotFound();
        }

        ViewBag.Related = await _db.Tents
            .Include(t => t.Category)
            .Where(t => t.Id != id && t.IsAvailable)
            .Take(3)
            .ToListAsync();

        return View(tent);
    }
}
