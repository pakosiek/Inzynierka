using Inzynierka.Data;
using Inzynierka.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Inzynierka.Controllers
{
    [Authorize]
    public class ProfilController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;
        private readonly ApplicationDbContext _context;

        public ProfilController(UserManager<ApplicationUser> userManager, IWebHostEnvironment env, ApplicationDbContext context)
        {
            _userManager = userManager;
            _env = env;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.IsAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            var mojeOceny = await _context.Oceny
                .Include(o => o.ZasobCyfrowy)
                    .ThenInclude(z => z.Kategoria)
                .Where(o => o.UzytkownikId == user.Id)
                .OrderByDescending(o => o.DataWystawienia)
                .ToListAsync();

            ViewBag.MojeOceny = mojeOceny;

            var ulubioneDane = await _context.UlubionePostacie
                .Where(u => u.UzytkownikId == user.Id)
                .OrderByDescending(u => u.DataDodania)
                .Select(u => new
                {
                    Postac = u.Postac,
                    KategoriaNazwa = _context.Set<PostacZasobu>()
                        .Where(pz => pz.PostacId == u.PostacId)
                        .Select(pz => pz.ZasobCyfrowy.Kategoria.Nazwa)
                        .FirstOrDefault() ?? "Inne"
                })
                .ToListAsync();

            var postaciePoKategoriach = ulubioneDane
                .GroupBy(x => x.KategoriaNazwa)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.Postac).ToList()
                );

            ViewBag.UlubionePostacie = postaciePoKategoriach;

            return View(user);
        }

        // --- DODANA BRAKUJĄCA METODA LISTA ---
        [HttpGet]
        public async Task<IActionResult> Lista(string kategoria, int? status, string sortOrder)
        {
            if (string.IsNullOrEmpty(kategoria))
            {
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            // Przekazanie zmiennych do widoku (ViewBag), żeby filtry na froncie wiedziały co jest aktywne
            ViewBag.Kategoria = kategoria;
            ViewBag.CurrentSort = sortOrder;
            ViewBag.ActiveStatus = status;
            ViewBag.OstatnioTekst = "Ostatnio zaktualizowane";

            // Baza zapytania - wyciągamy wpisy danego użytkownika z konkretnej kategorii
            var query = _context.Oceny
                .Include(o => o.ZasobCyfrowy)
                    .ThenInclude(z => z.Kategoria)
                .Where(o => o.UzytkownikId == user.Id && o.ZasobCyfrowy.Kategoria.Nazwa.ToUpper() == kategoria.ToUpper());

            // 1. Filtrowanie po statusie (1=W trakcie, 2=Ukończone itd.)
            if (status.HasValue)
            {
                query = query.Where(o => o.Status == status.Value);
            }

            // 2. Sortowanie
            switch (sortOrder)
            {
                case "date_asc":
                    query = query.OrderBy(o => o.DataWystawienia);
                    break;
                case "score_desc":
                    query = query.OrderByDescending(o => o.Wartosc);
                    break;
                case "score_asc":
                    // Najpierw sortujemy po ocenie, ale jeśli jest 0 (np. Planowane), zrzucamy na dół (lub górę)
                    query = query.OrderBy(o => o.Wartosc);
                    break;
                case "title_asc":
                    query = query.OrderBy(o => o.ZasobCyfrowy.Tytul);
                    break;
                case "title_desc":
                    query = query.OrderByDescending(o => o.ZasobCyfrowy.Tytul);
                    break;
                case "global_rating":
                    // Sortowanie po średniej globalnej ocenie dla danego zasobu
                    query = query.OrderByDescending(o => o.ZasobCyfrowy.Oceny.Where(x => x.Wartosc > 0).Average(x => (double?)x.Wartosc) ?? 0.0);
                    break;
                case "popularity":
                    // Sortowanie po ilości wystawionych ocen w ogóle dla danego zasobu
                    query = query.OrderByDescending(o => o.ZasobCyfrowy.Oceny.Count(x => x.Wartosc > 0));
                    break;
                case "date_desc":
                default:
                    query = query.OrderByDescending(o => o.DataWystawienia);
                    break;
            }

            var model = await query.ToListAsync();

            return View(model);
        }
        // --------------------------------------

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ZmienAwatar(IFormFile awatar)
        {
            try
            {
                if (awatar != null && awatar.Length > 0)
                {
                    var user = await _userManager.GetUserAsync(User);

                    using (var memoryStream = new MemoryStream())
                    {
                        await awatar.CopyToAsync(memoryStream);
                        byte[] imageBytes = memoryStream.ToArray();
                        string base64String = Convert.ToBase64String(imageBytes);

                        user.SciezkaAwatara = $"data:{awatar.ContentType};base64,{base64String}";
                    }

                    await _userManager.UpdateAsync(user);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("BŁĄD ZAPISU AWATARA: " + ex.Message);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}