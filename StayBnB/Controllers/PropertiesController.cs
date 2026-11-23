using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StayBnB.Data;
using StayBnB.Models;
using StayBnB.ViewModels;

namespace StayBnB.Controllers;
public class PropertiesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    public PropertiesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager) { _context = context; _userManager = userManager; }

    public async Task<IActionResult> Details(int id)
    {
        var property = await _context.HostProperties
            .Include(p => p.PropertyImages)
            .Include(p => p.Host)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (property == null) return NotFound();
        return View(property);
    }

    [Authorize(Roles = "Guest")]
    [HttpGet]
    public async Task<IActionResult> Book(int id)
    {
        if (!await _context.HostProperties.AnyAsync(p => p.Id == id)) return NotFound();
        return View(new BookingViewModel { PropertyId = id });
    }

    [Authorize(Roles = "Guest")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(BookingViewModel model)
    {
        var property = await _context.HostProperties.FirstOrDefaultAsync(p => p.Id == model.PropertyId);
        if (property == null) return NotFound();
        if (model.CheckOut <= model.CheckIn || model.CheckIn.Date < DateTime.Today)
            ModelState.AddModelError("", "Choose valid future check-in and check-out dates.");
        if (!ModelState.IsValid) return View(model);

        int nights = (model.CheckOut.Date - model.CheckIn.Date).Days;
        var user = await _userManager.GetUserAsync(User);
        decimal total = property.PricePerNight * nights;

        var booking = new Booking
        {
            PropertyId = property.Id,
            GuestId = user!.Id,
            CheckInDate = model.CheckIn,
            CheckOutDate = model.CheckOut,
            TotalPrice = total,
            Status = "Pending"
        };
        _context.Bookings.Add(booking);

        _context.Notifications.Add(new Notification { UserId = property.HostId, Title = "New Booking Request", Type = "Booking" });
        _context.ActivityLogs.Add(new ActivityLog { UserId = user.Id, Action = "BookingCreated", ActivityType = "Booking" });
        await _context.SaveChangesAsync();
        return RedirectToAction("MyBookings", "Bookings");
    }
}