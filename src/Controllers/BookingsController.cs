using System.Security.Claims;
using AirlineBooking424.Data;
using AirlineBooking424.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AirlineBooking424.Controllers;

[Authorize]
public class BookingsController(AirlineDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var flights = await db.Flights.AsNoTracking().Where(x => x.DepartureUtc > DateTime.UtcNow).OrderBy(x => x.DepartureUtc).ToListAsync();
        ViewBag.Flights = flights;
        return View(new BookingModel { OutboundDate = flights.FirstOrDefault()?.DepartureUtc.Date ?? DateTime.UtcNow.Date.AddDays(1) });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingModel model)
    {
        var options = await db.Flights.AsNoTracking().Where(x => x.DepartureUtc > DateTime.UtcNow).OrderBy(x => x.DepartureUtc).ToListAsync();
        ViewBag.Flights = options;
        if (model.ServiceClass is not ("Economy" or "VIP")) ModelState.AddModelError(nameof(model.ServiceClass), "Выберите доступный класс.");
        if (model.UseRewards && model.UpgradeWithRewards) ModelState.AddModelError("", "Выберите либо бесплатный перелёт, либо повышение класса.");
        if (model.ReturnFlightId.HasValue != model.ReturnDate.HasValue) ModelState.AddModelError(nameof(model.ReturnDate), "Для обратного пути укажите рейс и дату.");
        if (model.ReturnDate.HasValue && model.ReturnDate.Value.Date <= model.OutboundDate.Date) ModelState.AddModelError(nameof(model.ReturnDate), "Обратный вылет должен быть позже прямого.");
        if (!ModelState.IsValid) return View(model);

        await using var tx = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await db.Customers.SingleAsync(x => x.Id == userId);
        var flightIds = new[] { model.OutboundFlightId }.Concat(model.ReturnFlightId.HasValue ? new[] { model.ReturnFlightId.Value } : Array.Empty<int>()).Distinct().ToArray();
        var flights = await db.Flights.Where(x => flightIds.Contains(x.Id)).ToListAsync();
        if (flights.Count != flightIds.Length) { ModelState.AddModelError("", "Рейс не найден."); return View(model); }
        var legs = new List<(Flight Flight, DateTime Date)> { (flights.Single(x => x.Id == model.OutboundFlightId), model.OutboundDate.Date) };
        if (model.ReturnFlightId.HasValue) legs.Add((flights.Single(x => x.Id == model.ReturnFlightId), model.ReturnDate!.Value.Date));
        foreach (var leg in legs)
        {
            if (leg.Flight.DepartureUtc.Date != leg.Date) ModelState.AddModelError("", $"Дата не совпадает с расписанием рейса {leg.Flight.Number}.");
            var requestedClass = model.UpgradeWithRewards ? "VIP" : model.ServiceClass;
            var capacity = requestedClass == "VIP" ? leg.Flight.VipCapacity : leg.Flight.EconomyCapacity;
            var used = await db.BookingLegs.Where(x => x.FlightId == leg.Flight.Id && x.TravelDate == leg.Date && x.Booking.Status == "Reserved" && x.Booking.ServiceClass == requestedClass).SumAsync(x => (int?)x.Booking.SeatCount) ?? 0;
            if (capacity - used < model.SeatCount) ModelState.AddModelError("", $"На рейсе {leg.Flight.Number} недостаточно мест выбранного класса.");
        }
        var rewardCost = model.UseRewards ? 1000 * model.SeatCount * legs.Count : model.UpgradeWithRewards ? 500 * model.SeatCount * legs.Count : 0;
        if (model.UseRewards && user.RewardPoints < rewardCost) ModelState.AddModelError(nameof(model.UseRewards), "Недостаточно премиальных очков.");
        if (!ModelState.IsValid) return View(model);
        var actualClass = model.UpgradeWithRewards ? "VIP" : model.ServiceClass;
        var price = model.UseRewards ? 0m : legs.Sum(x => model.UpgradeWithRewards ? x.Flight.EconomyFare : model.ServiceClass == "VIP" ? x.Flight.VipFare : x.Flight.EconomyFare) * model.SeatCount;
        var booking = new Booking { CustomerId = userId, CreatedUtc = DateTime.UtcNow, RoundTrip = legs.Count == 2, ServiceClass = actualClass, SeatCount = model.SeatCount, RewardRedemption = model.UseRewards, RewardUpgrade = model.UpgradeWithRewards, TotalPrice = price, Status = "Reserved", Legs = legs.Select(x => new BookingLeg { FlightId = x.Flight.Id, TravelDate = x.Date }).ToList() };
        db.Bookings.Add(booking); if (model.UseRewards) user.RewardPoints -= rewardCost;
        await db.SaveChangesAsync(); await tx.CommitAsync();
        return RedirectToAction(nameof(Details), new { id = booking.Id });
    }

    public async Task<IActionResult> Mine() { var id = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!); return View(await db.Bookings.AsNoTracking().Include(x => x.Legs).ThenInclude(x => x.Flight).Where(x => x.CustomerId == id).OrderByDescending(x => x.CreatedUtc).ToListAsync()); }

    public async Task<IActionResult> Details(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var booking = await db.Bookings.AsNoTracking().Include(x => x.Legs).ThenInclude(x => x.Flight).SingleOrDefaultAsync(x => x.Id == id && x.CustomerId == userId);
        return booking is null ? NotFound() : View(booking);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var booking = await db.Bookings.Include(x => x.Legs).ThenInclude(x => x.Flight).SingleOrDefaultAsync(x => x.Id == id && x.CustomerId == userId);
        if (booking is null) return NotFound();
        var limit = booking.Legs.Min(x => x.Flight.DepartureUtc).AddHours(-72);
        if (booking.Status != "Reserved" || DateTime.UtcNow > limit) { TempData["Error"] = "Бронь нельзя отменить позднее чем за 72 часа до вылета."; return RedirectToAction(nameof(Details), new { id }); }
        booking.Status = "Cancelled";
        if (booking.RewardRedemption || booking.RewardUpgrade) { var user = await db.Customers.FindAsync(userId); user!.RewardPoints += (booking.RewardRedemption ? 1000 : 500) * booking.SeatCount * booking.Legs.Count; }
        await db.SaveChangesAsync(); TempData["Message"] = "Бронь отменена, места возвращены в доступный остаток.";
        return RedirectToAction(nameof(Details), new { id });
    }
}
