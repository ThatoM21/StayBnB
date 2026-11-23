using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StayBnB.Data;
using StayBnB.Models;

namespace StayBnB.Controllers;

[Authorize(Roles = "Admin,SuperAdmin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager) { _context = context; _userManager = userManager; }

    public async Task<IActionResult> Dashboard()
    {
        ViewBag.Users = await _userManager.Users.CountAsync();
        ViewBag.Pending = await _context.HostApplications.CountAsync(a => a.Status == "Pending");
        ViewBag.Properties = await _context.HostProperties.CountAsync();
        ViewBag.Bookings = await _context.Bookings.CountAsync();
        ViewBag.RecentLogs = await _context.ActivityLogs.OrderByDescending(a => a.CreatedAt).Take(8).ToListAsync();
        return View();
    }

    public async Task<IActionResult> HostRequests()
        => View(await _context.HostApplications.Include(a => a.ApplicationUser).Include(a => a.Property).OrderByDescending(a => a.AppliedAt).ToListAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ReviewApplication(int id, string decision)
    {
        var application = await _context.HostApplications.Include(a => a.Property).FirstOrDefaultAsync(a => a.Id == id);
        if (application == null) return NotFound();
        if (decision == "Approve")
        {
            var user = await _userManager.FindByIdAsync(application.ApplicationUserId);
            if (user == null) return NotFound();

            await _userManager.RemoveFromRoleAsync(user, "Guest");
            await _userManager.AddToRoleAsync(user, "Host");
            application.Status = "Approved";

            _context.Notifications.Add(new Notification { UserId = user.Id, Title = "Host Application Approved", Type = "Host" });
            _context.ActivityLogs.Add(new ActivityLog { UserId = (await _userManager.GetUserAsync(User))?.Id, Action = "HostApplicationApproved", ActivityType = "Admin" });
        }
        else if (decision == "Reject")
        {
            application.Status = "Rejected";
            _context.ActivityLogs.Add(new ActivityLog { UserId = (await _userManager.GetUserAsync(User))?.Id, Action = "HostApplicationRejected", ActivityType = "Admin" });
        }
        else return BadRequest();
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(HostRequests));
    }

    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Users()
    {
        var users = await _userManager.Users.ToListAsync();
        var result = new List<(ApplicationUser User, bool IsGuest, bool IsAdmin)>();
        foreach (var user in users)
            result.Add((user, await _userManager.IsInRoleAsync(user, "Guest"), await _userManager.IsInRoleAsync(user, "Admin")));
        return View(result);
    }

    [Authorize(Roles = "SuperAdmin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PromoteToAdmin(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null || !await _userManager.IsInRoleAsync(user, "Guest")) return NotFound();
        await _userManager.RemoveFromRoleAsync(user, "Guest");
        await _userManager.AddToRoleAsync(user, "Admin");
        _context.ActivityLogs.Add(new ActivityLog { UserId = (await _userManager.GetUserAsync(User))?.Id, Action = "RoleChanged", ActivityType = "Admin" });
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Users));
    }

    public async Task<IActionResult> ActivityLogs()
        => View(await _context.ActivityLogs.OrderByDescending(a => a.CreatedAt).Take(200).ToListAsync());
}