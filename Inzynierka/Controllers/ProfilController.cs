using Inzynierka.Data;
using Inzynierka.Models;
using Inzynierka.Services;
using Inzynierka.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Inzynierka.Controllers
{
    [Authorize]
    public class ProfilController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly MagazynZdjecCloudinary _magazynZdjec;
        private readonly ILogger<ProfilController> _logger;

        // Inicjalizuje kontroler usługami użytkownika, bazą danych i magazynem zdjęć.
        public ProfilController(UserManager<ApplicationUser> userManager, ApplicationDbContext context, MagazynZdjecCloudinary magazynZdjec, ILogger<ProfilController> logger)
        {
            _userManager = userManager;
            _context = context;
            _magazynZdjec = magazynZdjec;
            _logger = logger;
        }

        // Przygotowuje profil zalogowanego użytkownika, jego statystyki, aktywność i ulubione postacie.
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            ViewBag.IsAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            var statystyki = await _context.Oceny
                .AsNoTracking()
                .Where(o => o.UzytkownikId == user.Id && o.ZasobCyfrowy.Status == StatusZasobu.Zatwierdzony)
                .GroupBy(o => o.ZasobCyfrowy.Kategoria.Nazwa.ToUpper())
                .Select(g => new
                {
                    Kategoria = g.Key,
                    LiczbaWszystkich = g.Count(),
                    LiczbaWTrakcie = g.Count(o => o.Status == 1),
                    LiczbaUkonczonych = g.Count(o => o.Status == 2),
                    LiczbaWstrzymanych = g.Count(o => o.Status == 3),
                    LiczbaPorzuconych = g.Count(o => o.Status == 4),
                    LiczbaPlanowanych = g.Count(o => o.Status == 5),
                    LiczbaOcenionych = g.Count(o => o.Wartosc > 0),
                    SredniaOcen = g.Where(o => o.Wartosc > 0).Average(o => (double?)o.Wartosc) ?? 0
                })
                .ToDictionaryAsync(g => g.Kategoria, g => new ProfilStatystykiKategoriiViewModel
                {
                    LiczbaWszystkich = g.LiczbaWszystkich,
                    LiczbaWTrakcie = g.LiczbaWTrakcie,
                    LiczbaUkonczonych = g.LiczbaUkonczonych,
                    LiczbaWstrzymanych = g.LiczbaWstrzymanych,
                    LiczbaPorzuconych = g.LiczbaPorzuconych,
                    LiczbaPlanowanych = g.LiczbaPlanowanych,
                    LiczbaOcenionych = g.LiczbaOcenionych,
                    SredniaOcen = g.SredniaOcen
                });
            ViewBag.StatystykiKategorii = statystyki;

            var ostatnieAktywnosci = new Dictionary<string, List<Ocena>>();
            foreach (var kategoria in new[] { "GRA", "FILM", "SERIAL", "KSIAZKA", "MUZYKA" })
            {
                ostatnieAktywnosci[kategoria] = await _context.Oceny
                    .AsNoTracking()
                    .Include(o => o.ZasobCyfrowy).ThenInclude(z => z.Kategoria)
                    .Where(o => o.UzytkownikId == user.Id &&
                                o.ZasobCyfrowy.Status == StatusZasobu.Zatwierdzony &&
                                o.ZasobCyfrowy.Kategoria.Nazwa.ToUpper() == kategoria)
                    .OrderByDescending(o => o.DataWystawienia)
                    .Take(3)
                    .ToListAsync();
            }
            ViewBag.OstatnieAktywnosci = ostatnieAktywnosci;

            // TODO: Dodać wybór konkretnych zasobów, do których użytkownik chce przypiąć tę samą postać.
            var ulubioneDane = await _context.UlubionePostacie
                .Where(u => u.UzytkownikId == user.Id &&
                            u.Postac.Status == StatusZasobu.Zatwierdzony)
                .OrderByDescending(u => u.DataDodania)
                .Select(u => new
                {
                    Postac = u.Postac,
                    u.PostacId
                })
                .ToListAsync();

            var ulubionePostaciIds = ulubioneDane.Select(x => x.PostacId).ToArray();
            var zatwierdzoneKategoriePostaci = await _context.PostacieZasobow
                .Where(pz => ulubionePostaciIds.Contains(pz.PostacId) &&
                             pz.StatusPrzypisania == StatusZasobu.Zatwierdzony &&
                             !pz.CzyOczekujeNaUsuniecie &&
                             pz.ZasobCyfrowy.Status == StatusZasobu.Zatwierdzony)
                .Select(pz => new
                {
                    pz.PostacId,
                    KategoriaNazwa = pz.ZasobCyfrowy.Kategoria.Nazwa
                })
                .Distinct()
                .ToListAsync();

            var kategoriePoPostaci = zatwierdzoneKategoriePostaci
                .GroupBy(x => x.PostacId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.KategoriaNazwa).ToList());
            var wpisyPostaciPoKategoriach = ulubioneDane
                .SelectMany(x => kategoriePoPostaci.TryGetValue(x.PostacId, out var kategorie)
                    ? kategorie.Select(kategoria => new { Kategoria = kategoria, x.Postac })
                    : new[] { new { Kategoria = "Inne", x.Postac } });
            var postaciePoKategoriach = wpisyPostaciPoKategoriach
                .GroupBy(x => x.Kategoria)
                .ToDictionary(g => g.Key, g => g.Select(x => x.Postac).ToList());

            ViewBag.UlubionePostacie = postaciePoKategoriach;

            return View(user);
        }

        // Wyświetla listę zasobów użytkownika z filtrowaniem, sortowaniem i stronicowaniem wyników.
        [HttpGet]
        public async Task<IActionResult> Lista(string kategoria, int? status, string sortOrder, int strona = 1, bool fragment = false)
        {
            if (string.IsNullOrEmpty(kategoria))
            {
                return RedirectToAction(nameof(Index));
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();
            strona = Math.Max(1, strona);
            if (status.HasValue && (status.Value < 1 || status.Value > 5))
                status = null;

            ViewBag.Kategoria = kategoria;
            ViewBag.CurrentSort = sortOrder;
            ViewBag.ActiveStatus = status;
            ViewBag.OstatnioTekst = "Ostatnio zaktualizowane";

            var query = _context.Oceny
                .Include(o => o.ZasobCyfrowy)
                    .ThenInclude(z => z.Kategoria)
                .Where(o => o.UzytkownikId == user.Id && o.ZasobCyfrowy.Kategoria.Nazwa.ToUpper() == kategoria.ToUpper());

            if (status.HasValue)
            {
                query = query.Where(o => o.Status == status.Value);
            }

            switch (sortOrder)
            {
                case "date_asc":
                    query = query.OrderBy(o => o.DataWystawienia);
                    break;
                case "score_desc":
                    query = query.OrderByDescending(o => o.Wartosc);
                    break;
                case "score_asc":
                    query = query.OrderBy(o => o.Wartosc);
                    break;
                case "title_asc":
                    query = query.OrderBy(o => o.ZasobCyfrowy.Tytul);
                    break;
                case "title_desc":
                    query = query.OrderByDescending(o => o.ZasobCyfrowy.Tytul);
                    break;
                case "global_rating":
                    query = query.OrderByDescending(o => o.ZasobCyfrowy.Oceny.Where(x => x.Wartosc > 0).Average(x => (double?)x.Wartosc) ?? 0.0);
                    break;
                case "popularity":
                    query = query.OrderByDescending(o => o.ZasobCyfrowy.Oceny.Count(x => x.Wartosc > 0));
                    break;
                case "date_desc":
                default:
                    query = query.OrderByDescending(o => o.DataWystawienia);
                    break;
            }

            const int rozmiarStrony = 30;
            var liczbaWpisow = await query.CountAsync();
            var model = await query
                .AsNoTracking()
                .Skip((strona - 1) * rozmiarStrony)
                .Take(rozmiarStrony + 1)
                .ToListAsync();
            var czySaKolejne = model.Count > rozmiarStrony;
            if (czySaKolejne)
                model.RemoveAt(model.Count - 1);

            ViewBag.LiczbaWpisow = liczbaWpisow;
            ViewBag.CzySaKolejne = czySaKolejne;
            if (fragment)
            {
                Response.Headers["X-Has-More"] = czySaKolejne ? "true" : "false";
                return PartialView("_ListaElementy", model);
            }

            return View(model);
        }

        // Waliduje i zapisuje nowy awatar użytkownika w Cloudinary, a następnie aktualizuje jego profil.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ZmienAwatar(IFormFile awatar)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();
            if (awatar == null || awatar.Length == 0)
            {
                TempData["ErrorMessage"] = "Wybierz plik awatara.";
                return RedirectToAction(nameof(Index));
            }

            string? nowyIdAwatara = null;
            try
            {
                const long maksymalnyRozmiar = 5 * 1024 * 1024;
                if (awatar.Length > maksymalnyRozmiar)
                    throw new InvalidDataException("Awatar może mieć maksymalnie 5 MB.");

                await using var strumien = new MemoryStream();
                await awatar.CopyToAsync(strumien);
                var dane = strumien.ToArray();
                var format = RozpoznajFormatObrazu(dane);
                if (format == null)
                    throw new InvalidDataException("Wybierz prawidłowy plik PNG, JPEG, GIF, BMP lub WebP.");

                await using var daneDoWyslania = new MemoryStream(dane);
                var poprzedniIdAwatara = user.IdAwataraZewnetrznego;
                var nowyAwatar = await _magazynZdjec.ZapiszAwatarAsync(daneDoWyslania, awatar.FileName, format);
                nowyIdAwatara = nowyAwatar.PublicId;
                user.SciezkaAwatara = nowyAwatar.Sciezka;
                user.IdAwataraZewnetrznego = nowyAwatar.PublicId;

                var wynik = await _userManager.UpdateAsync(user);
                if (!wynik.Succeeded)
                {
                    await BezpiecznieUsunAwatar(nowyIdAwatara);
                    nowyIdAwatara = null;
                    TempData["ErrorMessage"] = "Nie udało się zapisać awatara: " + string.Join(" ", wynik.Errors.Select(e => e.Description));
                    return RedirectToAction(nameof(Index));
                }

                nowyIdAwatara = null;
                if (!string.IsNullOrWhiteSpace(poprzedniIdAwatara) && poprzedniIdAwatara != nowyAwatar.PublicId)
                    await BezpiecznieUsunAwatar(poprzedniIdAwatara);

                TempData["SuccessMessage"] = "Awatar został zaktualizowany.";
            }
            catch (InvalidDataException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }
            catch (Exception ex)
            {
                if (!string.IsNullOrWhiteSpace(nowyIdAwatara))
                    await BezpiecznieUsunAwatar(nowyIdAwatara);
                _logger.LogError(ex, "Nie udało się zaktualizować awatara użytkownika {UserId}.", user.Id);
                TempData["ErrorMessage"] = "Nie udało się zaktualizować awatara. Spróbuj ponownie.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Rozpoznaje obsługiwany format obrazu na podstawie sygnatury zapisanych danych.
        private static string? RozpoznajFormatObrazu(byte[] dane)
        {
            if (dane.Length >= 8 && dane.AsSpan(0, 8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 })) return ".png";
            if (dane.Length >= 3 && dane[0] == 0xFF && dane[1] == 0xD8 && dane[2] == 0xFF) return ".jpg";
            if (dane.Length >= 6 && System.Text.Encoding.ASCII.GetString(dane, 0, 3) == "GIF") return ".gif";
            if (dane.Length >= 2 && dane[0] == (byte)'B' && dane[1] == (byte)'M') return ".bmp";
            if (dane.Length >= 12 && System.Text.Encoding.ASCII.GetString(dane, 0, 4) == "RIFF" &&
                System.Text.Encoding.ASCII.GetString(dane, 8, 4) == "WEBP") return ".webp";
            return null;
        }

        // Usuwa awatar z Cloudinary i zapisuje ostrzeżenie w logach, jeśli operacja się nie powiedzie.
        private async Task BezpiecznieUsunAwatar(string? publicId)
        {
            try
            {
                await _magazynZdjec.UsunOpublikowaneAsync(publicId);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Nie udało się usunąć awatara Cloudinary {PublicId}.", publicId);
            }
        }
    }
}
