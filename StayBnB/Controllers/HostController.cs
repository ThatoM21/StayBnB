using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StayBnB.Data;
using StayBnB.Models;
using StayBnB.ViewModels;
using StayBnB.Data;
using StayBnB.Models;
using StayBnB.ViewModels;

namespace StayBnB.Controllers;

[Authorize(Roles = "Guest,Host")]
public class HostController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _environment;

    public HostController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment environment)
    {
        _context = context; _userManager = userManager; _environment = environment;
    }

    [Authorize(Roles = "Guest")]
    [HttpGet]
    public IActionResult Apply() => View(new HostApplicationViewModel());

    [Authorize(Roles = "Guest")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Apply(HostApplicationViewModel model)
    {
        if (model.Image == null || model.Image.Length == 0)
            ModelState.AddModelError(nameof(model.Image), "Please upload at least one property image.");
        if (!ModelState.IsValid) return View(model);

        var user = await _userManager.GetUserAsync(User);
        string folder = Path.Combine(_environment.WebRootPath, "uploads");
        Directory.CreateDirectory(folder);
        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.Image!.FileName);
        using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
            await model.Image.CopyToAsync(stream);

        var property = new HostProperty
        {
            Title = model.Title,
            Description = model.Description,
            PricePerNight = model.PricePerNight,
            HostId = user!.Id,
            Address = model.Address
        };
        _context.HostProperties.Add(property);
        await _context.SaveChangesAsync();

        _context.PropertyImages.Add(new PropertyImage { PropertyId = property.Id, ImageUrl = "/uploads/" + fileName });

        _context.HostApplications.Add(new HostApplication
        {
            ApplicationUserId = user.Id,
            PropertyId = property.Id,
            Status = "Pending"
        });

        _context.ActivityLogs.Add(new ActivityLog { UserId = user.Id, Action = "HostApplicationSubmitted", ActivityType = "Host" });
        await _context.SaveChangesAsync();
        TempData["Message"] = "Your host application has been submitted for review.";
        return RedirectToAction(nameof(Status));
    }

    [Authorize(Roles = "Guest")]
    public async Task<IActionResult> Status()
    {
        var user = await _userManager.GetUserAsync(User);
        return View(await _context.HostApplications
            .Include(a => a.Property)
            .Where(a => a.ApplicationUserId == user!.Id)
            .OrderByDescending(a => a.AppliedAt)
            .ToListAsync());
    }

    [Authorize(Roles = "Host")]
    public async Task<IActionResult> Dashboard()
    {
        var user = await _userManager.GetUserAsync(User);
        var properties = await _context.HostProperties
            .Include(p => p.Bookings)
            .Where(p => p.HostId == user!.Id)
            .ToListAsync();
        return View(properties);
    }

    [Authorize(Roles = "Host")]
    public async Task<IActionResult> BookingRequests()
    {
        var user = await _userManager.GetUserAsync(User);
        var bookings = await _context.Bookings
            .Include(b => b.Property)
            .Include(b => b.Guest)
            .Where(b => b.Property!.HostId == user!.Id)
            .OrderByDescending(b => b.Id)
            .ToListAsync();
        return View(bookings);
    }

    [Authorize(Roles = "Host")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateBooking(int id, string status)
    {
        var user = await _userManager.GetUserAsync(User);
        var booking = await _context.Bookings
            .Include(b => b.Property)
            .FirstOrDefaultAsync(b => b.Id == id && b.Property!.HostId == user!.Id);
        if (booking == null || (status != "Approved" && status != "Rejected")) return NotFound();
        booking.Status = status;

        _context.Notifications.Add(new Notification { UserId = booking.GuestId, Title = "Booking Status Updated", Type = "Booking" });
        _context.ActivityLogs.Add(new ActivityLog { UserId = user.Id, Action = "BookingStatusUpdated", ActivityType = "Booking" });
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(BookingRequests));
    }
}