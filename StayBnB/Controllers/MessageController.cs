using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StayBnB.Data;
using StayBnB.Models;

namespace StayBnB.Controllers;

[Authorize]
public class MessagesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    public MessagesController(ApplicationDbContext context, UserManager<ApplicationUser> userManager) { _context = context; _userManager = userManager; }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        var messages = await _context.Messages
            .Where(m => m.SenderId == user!.Id || m.ReceiverId == user.Id)
            .OrderByDescending(m => m.Timestamp)
            .ToListAsync();
        return View(messages);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Send(string receiverEmail, string content)
    {
        var sender = await _userManager.GetUserAsync(User);
        var receiver = await _userManager.FindByEmailAsync(receiverEmail);
        if (receiver == null || string.IsNullOrWhiteSpace(content))
        {
            TempData["Error"] = "Enter a valid recipient email and message.";
            return RedirectToAction(nameof(Index));
        }

        _context.Messages.Add(new Message
        {
            SenderId = sender!.Id,
            ReceiverId = receiver.Id,
            Content = content
        });
        await _context.SaveChangesAsync();
        TempData["Message"] = "Message sent successfully.";
        return RedirectToAction(nameof(Index));
    }
}