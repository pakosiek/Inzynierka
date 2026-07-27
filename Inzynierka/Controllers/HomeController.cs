using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inzynierka.Data;
using Inzynierka.Models;

namespace Inzynierka.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ostatnieZasoby = await _context.ZasobyCyfrowe
                .Include(z => z.Kategoria)
                .OrderByDescending(z => z.Id)
                .Take(6)
                .ToListAsync();

            return View(ostatnieZasoby);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}