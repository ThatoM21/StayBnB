using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StayBnB.Data;
using StayBnB.Models;

namespace StayBnB.Controllers;

[Authorize(Roles = "Guest")]
public class BookingsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _environment;
    public BookingsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment environment)
    { _context = context; _userManager = userManager; _environment = environment; }

    public async Task<IActionResult> MyBookings()
    {
        var user = await _userManager.GetUserAsync(User);
        return View(await _context.Bookings
            .Include(b => b.Property)
            .Where(b => b.GuestId == user!.Id)
            .OrderByDescending(b => b.Id)
            .ToListAsync());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UploadDocument(int bookingId, IFormFile? document)
    {
        var user = await _userManager.GetUserAsync(User);
        var booking = await _context.Bookings
            .Include(b => b.GuestCheckin)
            .FirstOrDefaultAsync(b => b.Id == bookingId && b.GuestId == user!.Id && b.Status == "Approved");

        if (booking == null) return NotFound();

        if (document == null || document.Length == 0)
        {
            TempData["Error"] = "Choose an ID or passport file first.";
            return RedirectToAction(nameof(MyBookings));
        }

        string folder = Path.Combine(_environment.WebRootPath, "uploads", "documents");
        Directory.CreateDirectory(folder);
        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(document.FileName);
        using (var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create))
            await document.CopyToAsync(stream);

        var guestCheckin = booking.GuestCheckin;
        if (guestCheckin == null)
        {
            guestCheckin = new GuestCheckIn
            {
                BookingId = booking.Id,
                CheckinProcessId = 1,
                Status = "Pending"
            };
            _context.GuestCheckIns.Add(guestCheckin);
            await _context.SaveChangesAsync();
        }

        _context.GuestDocuments.Add(new GuestDocument
        {
            GuestCheckinId = guestCheckin.Id,
            DocumentType = "ID/Passport",
            FileName = fileName,
            Status = "Pending"
        });

        _context.Notifications.Add(new Notification { UserId = booking.GuestId, Title = "Document Uploaded", Type = "Verification" });
        await _context.SaveChangesAsync();
        TempData["Message"] = "Document uploaded for host verification.";
        return RedirectToAction(nameof(MyBookings));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(int propertyId, DateTime checkIn, DateTime checkOut, int travelers)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null) return Challenge();

        var property = await _context.HostProperties.FindAsync(propertyId);
        if (property == null) return NotFound();

        if (checkOut <= checkIn)
        {
            TempData["Error"] = "Check-out date must be after check-in date.";
            return RedirectToAction("Details", "Properties", new { id = propertyId });
        }

        int nights = (checkOut - checkIn).Days;
        if (nights <= 0) nights = 1;

        decimal cleaningFee = 300m; // Standard cleaning fee
        decimal serviceFee = 372m;  // Standard service fee matching assignment screenshots
        decimal totalPrice = (property.PricePerNight * nights) + cleaningFee + serviceFee;

        var booking = new Booking
        {
            PropertyId = propertyId,
            GuestId = user.Id,
            CheckInDate = checkIn,
            CheckOutDate = checkOut,
            TotalPrice = totalPrice,
            Status = "Pending"
        };

        _context.Bookings.Add(booking);

        // Create corresponding Payment record per ER schema
        _context.Payments.Add(new Payment
        {
            Booking = booking,
            Amount = totalPrice,
            Status = "Pending"
        });

        // Notify Host
        _context.Notifications.Add(new Notification
        {
            UserId = property.HostId,
            Title = "New Booking Request",
            Type = "Booking"
        });

        await _context.SaveChangesAsync();

        TempData["Message"] = "Reservation requested successfully!";
        return RedirectToAction(nameof(MyBookings));
    }

}