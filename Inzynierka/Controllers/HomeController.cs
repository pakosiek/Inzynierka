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
            // 1. Ostatnio dodane nowości (np. 4 najnowsze zasoby z uwzględnieniem kategorii)
            var ostatnieZasoby = await _context.ZasobyCyfrowe
                .Include(z => z.Kategoria)
                .Where(z => z.Status == StatusZasobu.Zatwierdzony)
                .OrderByDescending(z => z.Id)
                .Take(4)
                .ToListAsync();

            // 2. Najwyżej oceniane (globalny ranking na podstawie średniej ocen > 0)
            var najwyzejOceniane = await _context.ZasobyCyfrowe
                .Include(z => z.Kategoria)
                .Where(z => z.Status == StatusZasobu.Zatwierdzony)
                .Select(z => new {
                    Zasob = z,
                    SredniaOcen = _context.Oceny
                        .Where(o => o.ZasobCyfrowyId == z.Id && o.Wartosc > 0)
                        .Average(o => (double?)o.Wartosc) ?? 0,
                    LiczbaGlosow = _context.Oceny
                        .Count(o => o.ZasobCyfrowyId == z.Id && o.Wartosc > 0)
                })
                .Where(x => x.LiczbaGlosow > 0) // Pokazujemy tylko te, które ktoś ocenił
                .OrderByDescending(x => x.SredniaOcen)
                .Take(5)
                .ToListAsync();

            // Przekazujemy ranking do widoku za pomocą ViewBag (lub możemy zrobić ViewModel)
            ViewBag.NajwyzejOceniane = najwyzejOceniane;

            return View(ostatnieZasoby);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Error()
        {
            return View();
        }
    }
}