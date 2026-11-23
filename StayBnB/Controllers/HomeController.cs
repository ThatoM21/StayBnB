using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StayBnB.Data;
using System.Diagnostics;

namespace StayBnB.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        public HomeController(ApplicationDbContext context) { _context = context; }

        public async Task<IActionResult> Index()
        {
            var properties = await _context.HostProperties
                .Include(p => p.PropertyImages)
                .OrderByDescending(p => p.Id)
                .ToListAsync();
            return View(properties);
        }



    }

}
