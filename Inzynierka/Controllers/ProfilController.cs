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

            var mojeOceny = await _context.Oceny
                .Include(o => o.ZasobCyfrowy)
                    .ThenInclude(z => z.Kategoria)
                .Where(o => o.UzytkownikId == user.Id)
                .OrderByDescending(o => o.DataWystawienia)
                .ToListAsync();

            ViewBag.MojeOceny = mojeOceny;

            return View(user);
        }

        // ZAKTUALIZOWANA METODA: Dodano parametr int? status
        public async Task<IActionResult> Lista(string kategoria, string sortOrder, int? status)
        {
            if (string.IsNullOrEmpty(kategoria)) return RedirectToAction(nameof(Index));

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            string ostatnioTekst = kategoria.ToUpper() switch
            {
                "GRA" => "Ostatnio grane",
                "ANIME" or "FILM" or "SERIAL" => "Ostatnio oglądane",
                "MANGA" => "Ostatnio czytane",
                _ => "Ostatnio aktualizowane"
            };

            ViewBag.OstatnioTekst = ostatnioTekst;
            ViewBag.Kategoria = kategoria.ToUpper();
            ViewBag.CurrentSort = sortOrder;

            // Przekazanie aktywnego statusu do widoku (aby podświetlić przycisk)
            ViewBag.ActiveStatus = status;

            var ocenyQuery = _context.Oceny
                .Include(o => o.ZasobCyfrowy)
                    .ThenInclude(z => z.Kategoria)
                .Where(o => o.UzytkownikId == user.Id && o.ZasobCyfrowy.Kategoria.Nazwa.ToUpper() == kategoria.ToUpper());

            // NOWOŚĆ: Filtrowanie po statusie, jeśli został przekazany w URL
            if (status.HasValue)
            {
                ocenyQuery = ocenyQuery.Where(o => o.Status == status.Value);
            }

            ocenyQuery = sortOrder switch
            {
                "score_desc" => ocenyQuery.OrderByDescending(o => o.Wartosc),
                "score_asc" => ocenyQuery.OrderBy(o => o.Wartosc),
                "title_asc" => ocenyQuery.OrderBy(o => o.ZasobCyfrowy.Tytul),
                "title_desc" => ocenyQuery.OrderByDescending(o => o.ZasobCyfrowy.Tytul),
                "global_rating" => ocenyQuery.OrderByDescending(o => _context.Oceny
                                        .Where(all => all.ZasobCyfrowyId == o.ZasobCyfrowyId && all.Wartosc > 0)
                                        .Average(all => (double?)all.Wartosc) ?? 0),
                "popularity" => ocenyQuery.OrderByDescending(o => _context.Oceny
                                        .Count(all => all.ZasobCyfrowyId == o.ZasobCyfrowyId)),
                "date_asc" => ocenyQuery.OrderBy(o => o.DataWystawienia),
                _ => ocenyQuery.OrderByDescending(o => o.DataWystawienia)
            };

            return View(await ocenyQuery.ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> ZmienAwatar(IFormFile awatar)
        {
            try
            {
                if (awatar != null && awatar.Length > 0)
                {
                    var user = await _userManager.GetUserAsync(User);

                    string webRootPath = _env.WebRootPath;
                    if (string.IsNullOrWhiteSpace(webRootPath))
                    {
                        webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                    }

                    var folderDocelowy = Path.Combine(webRootPath, "images", "awatary");
                    if (!Directory.Exists(folderDocelowy))
                    {
                        Directory.CreateDirectory(folderDocelowy);
                    }

                    var nazwaPliku = Guid.NewGuid().ToString() + "_" + Path.GetFileName(awatar.FileName);
                    var pelnaSciezka = Path.Combine(folderDocelowy, nazwaPliku);

                    using (var stream = new FileStream(pelnaSciezka, FileMode.Create))
                    {
                        await awatar.CopyToAsync(stream);
                    }

                    if (!string.IsNullOrEmpty(user.SciezkaAwatara))
                    {
                        var staraSciezka = Path.Combine(webRootPath, user.SciezkaAwatara.TrimStart('/', '\\'));
                        if (System.IO.File.Exists(staraSciezka))
                        {
                            System.IO.File.Delete(staraSciezka);
                        }
                    }

                    user.SciezkaAwatara = "/images/awatary/" + nazwaPliku;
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