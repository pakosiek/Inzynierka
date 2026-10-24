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
            // pobieranie najnowszych zasobów do wyświetlenia na stronie głownej
            var ostatnieZasoby = await _context.ZasobyCyfrowe
                .Include(z => z.Kategoria)
                .Where(z => z.Status == StatusZasobu.Zatwierdzony)
                .OrderByDescending(z => z.Id)
                .Take(4)
                .ToListAsync();
            //pobieranie najlepszych zasobów do wyświetlenia na stronie głównej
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
                .Where(x => x.LiczbaGlosow > 0)
                .OrderByDescending(x => x.SredniaOcen)
                .ThenByDescending(x => x.LiczbaGlosow)
                .Take(5)
                .ToListAsync();

            ViewBag.NajwyzejOceniane = najwyzejOceniane;

            return View(ostatnieZasoby);
        }
        // Metoda do wyświetlania polityki prywatności
        public IActionResult Privacy()
        {
            return View();
        }

        // Metoda do przechwytywania wyjątków systemowych i wyświetlania customowego ekranu błędu
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}
