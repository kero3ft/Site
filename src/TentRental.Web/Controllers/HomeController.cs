using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TentRental.Web.Data;
using TentRental.Web.Models;
using TentRental.Web.Models.ViewModels;

namespace TentRental.Web.Controllers;

public class HomeController : Controller
{
    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var vm = new HomeIndexVm
        {
            FeaturedTents = await _db.Tents
                .Include(t => t.Category)
                .Where(t => t.IsFeatured && t.IsAvailable)
                .OrderByDescending(t => t.DailyRate)
                .ToListAsync(),
            Categories = await _db.Categories.OrderBy(c => c.Id).ToListAsync()
        };

        return View(vm);
    }

    public IActionResult About() => View();

    [HttpGet]
    public IActionResult Contact() => View(new ContactFormVm());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Contact(ContactFormVm model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        TempData["ContactOk"] = "وصلت رسالتك. فريق خيام الملك هيتواصل معاك خلال ساعات.";
        return RedirectToAction(nameof(Contact));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
