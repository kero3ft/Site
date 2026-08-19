using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TentRental.Web.Data;
using TentRental.Web.Models;
using TentRental.Web.Models.ViewModels;

namespace TentRental.Web.Controllers;

public class BookingController : Controller
{
    private readonly AppDbContext _db;

    public BookingController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Create(int? tentId)
    {
        var tents = await _db.Tents.Where(t => t.IsAvailable).OrderBy(t => t.NameAr).ToListAsync();
        var selected = tentId.HasValue
            ? tents.FirstOrDefault(t => t.Id == tentId.Value)
            : tents.FirstOrDefault();

        var vm = new BookingFormVm
        {
            TentId = selected?.Id ?? 0,
            TentName = selected?.NameAr,
            DailyRate = selected?.DailyRate ?? 0,
            AvailableTents = tents
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingFormVm model)
    {
        var tents = await _db.Tents.Where(t => t.IsAvailable).OrderBy(t => t.NameAr).ToListAsync();
        model.AvailableTents = tents;

        var tent = tents.FirstOrDefault(t => t.Id == model.TentId);
        if (tent is null)
        {
            ModelState.AddModelError(nameof(model.TentId), "اختار خيمة متاحة.");
        }

        if (model.EndDate < model.StartDate)
        {
            ModelState.AddModelError(nameof(model.EndDate), "تاريخ النهاية لازم يكون بعد البداية.");
        }

        if (model.StartDate.Date < DateTime.Today)
        {
            ModelState.AddModelError(nameof(model.StartDate), "لا يمكن الحجز في تاريخ سابق.");
        }

        if (!ModelState.IsValid || tent is null)
        {
            model.TentName = tent?.NameAr;
            model.DailyRate = tent?.DailyRate ?? 0;
            return View(model);
        }

        var days = Math.Max(1, (model.EndDate.Date - model.StartDate.Date).Days);
        var total = tent.DailyRate * days;

        var overlap = await _db.Bookings.AnyAsync(b =>
            b.TentId == tent.Id &&
            b.Status != "Cancelled" &&
            model.StartDate.Date < b.EndDate &&
            model.EndDate.Date > b.StartDate);

        if (overlap)
        {
            ModelState.AddModelError(string.Empty, "الخيمة محجوزة في الفترة دي. اختار معاد تاني أو خيمة مختلفة.");
            model.TentName = tent.NameAr;
            model.DailyRate = tent.DailyRate;
            return View(model);
        }

        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.Phone == model.Phone);
        if (customer is null)
        {
            customer = new Customer
            {
                FullName = model.FullName,
                Phone = model.Phone,
                Email = model.Email,
                City = model.City
            };
            _db.Customers.Add(customer);
            await _db.SaveChangesAsync();
        }
        else
        {
            customer.FullName = model.FullName;
            customer.Email = model.Email ?? customer.Email;
            customer.City = model.City ?? customer.City;
        }

        var booking = new Booking
        {
            CustomerId = customer.Id,
            TentId = tent.Id,
            StartDate = model.StartDate.Date,
            EndDate = model.EndDate.Date,
            EventLocation = model.EventLocation,
            EventType = model.EventType,
            GuestsCount = model.GuestsCount,
            Notes = model.Notes,
            Status = "Pending",
            TotalAmount = total
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Confirmation), new { id = booking.Id });
    }

    public async Task<IActionResult> Confirmation(int id)
    {
        var booking = await _db.Bookings
            .Include(b => b.Tent)
            .Include(b => b.Customer)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking is null)
        {
            return NotFound();
        }

        return View(booking);
    }
}
