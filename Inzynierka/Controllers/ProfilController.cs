using Inzynierka.Data;
using Inzynierka.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

            // Pobieranie ocen (zostaje bez zmian)
            var mojeOceny = await _context.Oceny
                .Include(o => o.ZasobCyfrowy)
                    .ThenInclude(z => z.Kategoria)
                .Where(o => o.UzytkownikId == user.Id)
                .OrderByDescending(o => o.DataWystawienia)
                .ToListAsync();

            ViewBag.MojeOceny = mojeOceny;

            // NOWOŚĆ: Pobieranie ulubionych postaci i wyciąganie kategorii przez tabelę łączącą PostacZasobu
            var ulubioneDane = await _context.UlubionePostacie
                .Where(u => u.UzytkownikId == user.Id)
                .OrderByDescending(u => u.DataDodania)
                .Select(u => new
                {
                    Postac = u.Postac,
                    // Pobieramy nazwę kategorii z PIERWSZEGO zasobu, do jakiego przypisana jest postać.
                    // Jeśli postać nie jest jeszcze nigdzie przypisana, trafi do kategorii "Inne".
                    KategoriaNazwa = _context.Set<PostacZasobu>()
                        .Where(pz => pz.PostacId == u.PostacId)
                        .Select(pz => pz.ZasobCyfrowy.Kategoria.Nazwa)
                        .FirstOrDefault() ?? "Inne"
                })
                .ToListAsync();

            // Grupujemy uzyskane wyniki po nazwie kategorii do słownika
            var postaciePoKategoriach = ulubioneDane
                .GroupBy(x => x.KategoriaNazwa)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.Postac).ToList()
                );

            ViewBag.UlubionePostacie = postaciePoKategoriach;

            return View(user);
        }


        [HttpPost]
        public async Task<IActionResult> ZmienAwatar(IFormFile awatar)
        {
            try
            {
                if (awatar != null && awatar.Length > 0)
                {
                    var user = await _userManager.GetUserAsync(User);

                    // KONWERSJA PLIKU NA TEKST BASE64
                    using (var memoryStream = new MemoryStream())
                    {
                        await awatar.CopyToAsync(memoryStream);
                        byte[] imageBytes = memoryStream.ToArray();
                        string base64String = Convert.ToBase64String(imageBytes);

                        // Zapisujemy bezpośrednio jako tekstowy Data URI w modelu użytkownika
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