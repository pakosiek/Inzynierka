using Humanizer;
using Inzynierka.Data;
using Inzynierka.Models;
using Inzynierka.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Inzynierka.Controllers
{
    public class ZasobCyfrowyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        private readonly UserManager<ApplicationUser> _userManager;

        public ZasobCyfrowyController(
            ApplicationDbContext context,
            IWebHostEnvironment webHostEnvironment,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
            _userManager = userManager;
        }

        // GET: ZasobCyfrowy
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index(int strona = 1)
        {
            const int rozmiarStrony = 20;
            strona = Math.Max(1, strona);
            var zasoby = _context.ZasobyCyfrowe
                .Include(z => z.Kategoria)
                .Include(z => z.ZasobNadrzedny)
                .Include(z => z.Uzytkownik)
                .OrderByDescending(z => z.Status == StatusZasobu.Oczekujacy)
                .ThenByDescending(z => z.Id);
            var liczbaZasobow = await zasoby.CountAsync();
            ViewBag.Strona = strona;
            ViewBag.LiczbaStron = Math.Max(1, (int)Math.Ceiling(liczbaZasobow / (double)rozmiarStrony));
            ViewBag.OczekujaceEdycje = await _context.EdycjeZasobow
                .Include(e => e.ZasobCyfrowy).Include(e => e.Uzytkownik)
                .Where(e => e.Status == StatusZasobu.Oczekujacy).ToListAsync();
            return View(await zasoby.Skip((strona - 1) * rozmiarStrony).Take(rozmiarStrony).ToListAsync());
        }

        // GET: ZasobCyfrowy/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id, int strona = 1)
        {
            if (id == null) return NotFound();

            var zasobCyfrowy = await _context.ZasobyCyfrowe
                .Include(z => z.Kategoria)
                .Include(z => z.ZasobNadrzedny) // To pobiera Prequel / Bazę
                .Include(z => z.GatunkiZasobu).ThenInclude(gz => gz.Gatunek)
                .Include(z => z.CechyZasobu).ThenInclude(cz => cz.CechaKategorii)
                .Include(z => z.PostaciZasobu.Where(pz => pz.Postac.Status == Inzynierka.Models.StatusZasobu.Zatwierdzony))
                    .ThenInclude(pz => pz.Postac)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (zasobCyfrowy == null ||
                (zasobCyfrowy.Status != StatusZasobu.Zatwierdzony && !User.IsInRole("Admin")))
                return NotFound();

            // --- PAGINACJA KOMENTARZY ---
            int limitKomentarzy = 5;

            // Pobieramy TYLKO główne wątki. Sortujemy po popularności (łapki w górę), a w przypadku remisu - najnowsze na górze.
            var queryGlowne = _context.Komentarze
                .Where(k => k.ZasobCyfrowyId == id && k.KomentarzNadrzednyId == null)
                // Sortuje po łącznej sumie wszystkich oddanych głosów na dany komentarz
                .OrderByDescending(k => k.Reakcje.Count)
                .ThenByDescending(k => k.DataDodania);

            // Wyliczamy strony dla paginacji
            int totalGlowne = await queryGlowne.CountAsync();
            ViewBag.TotalPages = (int)Math.Ceiling(totalGlowne / (double)limitKomentarzy);
            ViewBag.CurrentPage = strona;

            // Pobieramy 5 głównych wątków dla aktualnej strony
            var pobraneGlowne = await queryGlowne
                .Include(k => k.Uzytkownik)
                .Include(k => k.Reakcje)
                .Skip((strona - 1) * limitKomentarzy)
                .Take(limitKomentarzy)
                .ToListAsync();

            var odpowiedzi = await _context.Komentarze
                .Include(k => k.Uzytkownik)
                .Include(k => k.Reakcje)
                .Where(k => k.ZasobCyfrowyId == id && k.KomentarzNadrzednyId != null)
                .ToListAsync();

            var wyselekcjonowaneKomentarze = new List<Komentarz>();
            wyselekcjonowaneKomentarze.AddRange(pobraneGlowne);
            wyselekcjonowaneKomentarze.AddRange(odpowiedzi);

            zasobCyfrowy.Komentarze = wyselekcjonowaneKomentarze;
            ViewBag.ZasobyPodrzedne = await _context.ZasobyCyfrowe
                .Where(z => z.ZasobNadrzednyId == id && z.Status == Inzynierka.Models.StatusZasobu.Zatwierdzony)
                .ToListAsync();

            var srednia = await _context.Oceny
                .Where(o => o.ZasobCyfrowyId == id && o.Wartosc > 0)
                .AverageAsync(o => (double?)o.Wartosc);

            ViewBag.SredniaOcen = srednia.HasValue ? Math.Round(srednia.Value, 2).ToString("0.00") : "N/A";

            ViewBag.OcenaUzytkownika = 0;
            ViewBag.StatusUzytkownika = 0;

            if (User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
                var ocenaUsera = await _context.Oceny
                    .FirstOrDefaultAsync(o => o.ZasobCyfrowyId == id && o.UzytkownikId == userId);

                if (ocenaUsera != null)
                {
                    ViewBag.OcenaUzytkownika = ocenaUsera.Wartosc;
                    ViewBag.StatusUzytkownika = ocenaUsera.Status;
                }
            }

            return View(zasobCyfrowy);
        }

        // GET: ZasobCyfrowy/Create
        [Authorize]
        public IActionResult Create()
        {
            ViewBag.KategorieList = _context.Kategorie
                .Select(c => new SelectListItem { Value = c.KategoriaId.ToString(), Text = c.Nazwa })
                .ToList();

            ViewBag.ZasobyNadrzedneList = _context.ZasobyCyfrowe
                .Select(z => new SelectListItem { Value = z.Id.ToString(), Text = z.Tytul })
                .ToList();

            return View();
        }

        // POST: ZasobCyfrowy/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create(
            [Bind("Id,Tytul,TytulyAlternatywne,Opis,KategoriaId,ZasobNadrzednyId")] ZasobCyfrowy zasobCyfrowy,
            int[] WybraneGatunki,
            Dictionary<int, string[]> WartosciCech,
            IFormFile? okladka)
        {
            zasobCyfrowy.UzytkownikId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
            zasobCyfrowy.Status = Inzynierka.Models.StatusZasobu.Oczekujacy;

            ModelState.Remove("Kategoria");
            ModelState.Remove("ZasobNadrzedny");
            ModelState.Remove("GatunkiZasobu");
            ModelState.Remove("CechyZasobu");
            ModelState.Remove("Uzytkownik");
            ModelState.Remove("UzytkownikId");

            if (!await CzyTerminPremieryJestPoprawny(zasobCyfrowy.KategoriaId, WartosciCech))
            {
                ModelState.AddModelError(string.Empty, "Wybierz poprawny rok, miesiąc i dzień premiery.");
            }

            if (ModelState.IsValid)
            {
                if (okladka != null && okladka.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await okladka.CopyToAsync(memoryStream);
                        var bytes = memoryStream.ToArray();
                        var base64 = Convert.ToBase64String(bytes);
                        // Zapisujemy plik w formacie Data URL w kolumnie SciezkaOkladki
                        zasobCyfrowy.SciezkaOkladki = $"data:{okladka.ContentType};base64,{base64}";
                    }
                }

                if (WybraneGatunki != null && WybraneGatunki.Length > 0)
                {
                    foreach (var gatunekId in WybraneGatunki)
                    {
                        zasobCyfrowy.GatunkiZasobu.Add(new GatunekZasobuCyfrowego { GatunekId = gatunekId });
                    }
                }

                if (WartosciCech != null && WartosciCech.Count > 0)
                {
                    foreach (var cecha in WartosciCech)
                    {
                        var czysteWartosci = cecha.Value.Where(v => !string.IsNullOrWhiteSpace(v)).ToArray();
                        if (czysteWartosci.Length > 0)
                        {
                            zasobCyfrowy.CechyZasobu.Add(new CechaKategoriiZasobuCyfrowego
                            {
                                CechaKategoriiId = cecha.Key,
                                Wartosc = string.Join(",", czysteWartosci)
                            });
                        }
                    }
                }

                _context.Add(zasobCyfrowy);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Zgłoszenie nowej gry zostało wysłane i oczekuje na zatwierdzenie przez administratora.";
                return RedirectToAction("Index", "Home");
            }

            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa", zasobCyfrowy.KategoriaId);
            ViewBag.ZasobyNadrzedneList = new SelectList(_context.ZasobyCyfrowe, "Id", "Tytul", zasobCyfrowy.ZasobNadrzednyId);
            return View(zasobCyfrowy);
        }

        // GET: ZasobCyfrowy/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var zasobCyfrowy = await _context.ZasobyCyfrowe
                .Include(z => z.GatunkiZasobu)
                .Include(z => z.CechyZasobu)
                .Include(z => z.PostaciZasobu).ThenInclude(pz => pz.Postac)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (zasobCyfrowy == null) return NotFound();

            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa", zasobCyfrowy.KategoriaId);
            ViewBag.ZasobyNadrzedneList = new SelectList(_context.ZasobyCyfrowe, "Id", "Tytul", zasobCyfrowy.ZasobNadrzednyId);
            return View(zasobCyfrowy);
        }

        // POST: ZasobCyfrowy/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,Tytul,TytulyAlternatywne,Opis,Status,KategoriaId,UzytkownikId,ZasobNadrzednyId")] ZasobCyfrowy zasobCyfrowy,
            int[] WybraneGatunki,
            Dictionary<int, string[]> WartosciCech,
            IFormFile? okladka,
            string? ProponowanePostacieIds)
        {
            if (id != zasobCyfrowy.Id) return NotFound();

            ModelState.Remove("Kategoria");
            ModelState.Remove("Uzytkownik");
            ModelState.Remove("ZasobNadrzedny");
            ModelState.Remove("GatunkiZasobu");
            ModelState.Remove("CechyZasobu");

            ModelState.Remove("UzytkownikId");
            ModelState.Remove("PostaciZasobu");
            ModelState.Remove("Oceny");
            ModelState.Remove("Komentarze");
            ModelState.Remove("Linki");
            ModelState.Remove("SlowaKluczowe");
            ModelState.Remove("ZgloszeniaNaduzycia");

            if (!await CzyTerminPremieryJestPoprawny(zasobCyfrowy.KategoriaId, WartosciCech))
            {
                ModelState.AddModelError(string.Empty, "Wybierz poprawny rok, miesiąc i dzień premiery.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var zasobWBazie = await _context.ZasobyCyfrowe.FirstOrDefaultAsync(z => z.Id == id);
                    if (zasobWBazie == null) return NotFound();

                    string? proponowanaSciezkaOkladki = null;
                    if (okladka != null && okladka.Length > 0)
                    {
                        using (var memoryStream = new MemoryStream())
                        {
                            await okladka.CopyToAsync(memoryStream);
                            byte[] imageBytes = memoryStream.ToArray();
                            string base64String = Convert.ToBase64String(imageBytes);
                            proponowanaSciezkaOkladki = $"data:{okladka.ContentType};base64,{base64String}";
                        }
                    }

                    string? proponowaneGatunki = WybraneGatunki != null && WybraneGatunki.Length > 0
                        ? string.Join(",", WybraneGatunki)
                        : null;

                    string? proponowaneCechyJson = WartosciCech != null && WartosciCech.Count > 0
                        ? System.Text.Json.JsonSerializer.Serialize(WartosciCech)
                        : null;

                    var propozycja = new EdycjaZasobu
                    {
                        ZasobCyfrowyId = zasobWBazie.Id,
                        UzytkownikId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier),
                        Status = Inzynierka.Models.StatusZasobu.Oczekujacy,
                        // NAPRAWA: Zmiana na UtcNow dla bazy PostgreSQL
                        DataZgloszenia = DateTime.UtcNow,

                        ProponowanyOpis = zasobCyfrowy.Opis,
                        ProponowanePostacieIds = ProponowanePostacieIds,
                        ProponowaneCechyJson = proponowaneCechyJson,
                        ProponowanyTytul = zasobCyfrowy.Tytul,
                        ProponowaneTytulyAlternatywne = zasobCyfrowy.TytulyAlternatywne,
                        ProponowanaSciezkaOkladki = proponowanaSciezkaOkladki,
                        ProponowaneGatunkiIds = proponowaneGatunki
                    };

                    _context.EdycjeZasobow.Add(propozycja);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Twoja propozycja edycji została wysłana do akceptacji!";
                }
                catch (Exception ex)
                {
                    // Koniec z cichym połykaniem błędów! Teraz od razu zobaczysz, co poszło nie tak.
                    TempData["ErrorMessage"] = "Wystąpił błąd podczas zapisu: " + (ex.InnerException?.Message ?? ex.Message);
                }

                return RedirectToAction("Details", new { id = zasobCyfrowy.Id });
            }

            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa", zasobCyfrowy.KategoriaId);
            ViewBag.ZasobyNadrzedneList = new SelectList(_context.ZasobyCyfrowe, "Id", "Tytul", zasobCyfrowy.ZasobNadrzednyId);
            return View(zasobCyfrowy);
        }

        // GET: ZasobCyfrowy/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var zasobCyfrowy = await _context.ZasobyCyfrowe
                .Include(z => z.Kategoria)
                .Include(z => z.ZasobNadrzedny)
                .Include(z => z.Uzytkownik)
                .Include(z => z.GatunkiZasobu).ThenInclude(gz => gz.Gatunek)
                .Include(z => z.CechyZasobu).ThenInclude(cz => cz.CechaKategorii)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (zasobCyfrowy == null) return NotFound();

            ViewBag.AutorJestAdministratorem = zasobCyfrowy.Uzytkownik != null
                && await _userManager.IsInRoleAsync(zasobCyfrowy.Uzytkownik, "Admin");

            return View(zasobCyfrowy);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ZablokujTworce(int id)
        {
            var zasob = await _context.ZasobyCyfrowe
                .Include(z => z.Uzytkownik)
                .FirstOrDefaultAsync(z => z.Id == id);

            if (zasob?.Uzytkownik == null)
                return NotFound();

            if (await _userManager.IsInRoleAsync(zasob.Uzytkownik, "Admin"))
            {
                TempData["BladModeracji"] = "Nie można zablokować konta administratora.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            if (!zasob.Uzytkownik.CzyZablokowany)
            {
                zasob.Uzytkownik.CzyZablokowany = true;
                await _context.SaveChangesAsync();
                TempData["KomunikatModeracji"] = $"Zablokowano konto {zasob.Uzytkownik.Pseudonim}.";
            }

            return RedirectToAction(nameof(Delete), new { id });
        }

        // GET: ZasobCyfrowy/Moderuj
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Moderuj(int id)
        {
            var edycja = await _context.EdycjeZasobow
                .Include(e => e.ZasobCyfrowy).ThenInclude(z => z.PostaciZasobu).ThenInclude(pz => pz.Postac)
                .Include(e => e.ZasobCyfrowy).ThenInclude(z => z.CechyZasobu).ThenInclude(cz => cz.CechaKategorii)
                .Include(e => e.ZasobCyfrowy).ThenInclude(z => z.GatunkiZasobu).ThenInclude(gz => gz.Gatunek)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (edycja == null || edycja.ZasobCyfrowy == null)
                return NotFound("Nie znaleziono propozycji edycji lub powiązanej gry.");

            // 1. Postacie
            ViewBag.AktualnePostacie = edycja.ZasobCyfrowy.PostaciZasobu.Select(pz => pz.Postac.ImieINazwisko).ToList();
            var proponowanePostacie = new List<string>();
            if (!string.IsNullOrWhiteSpace(edycja.ProponowanePostacieIds))
            {
                var noweIds = edycja.ProponowanePostacieIds.Split(',').Select(int.Parse).ToList();
                proponowanePostacie = await _context.Postacie.Where(p => noweIds.Contains(p.Id)).Select(p => p.ImieINazwisko).ToListAsync();
            }
            ViewBag.ProponowanePostacie = proponowanePostacie;

            // 2. Gatunki
            ViewBag.AktualneGatunki = edycja.ZasobCyfrowy.GatunkiZasobu.Select(gz => gz.Gatunek.Nazwa).ToList();
            var proponowaneGatunki = new List<string>();
            if (!string.IsNullOrWhiteSpace(edycja.ProponowaneGatunkiIds))
            {
                var gatunkiIds = edycja.ProponowaneGatunkiIds.Split(',').Select(int.Parse).ToList();
                proponowaneGatunki = await _context.Gatunki.Where(g => gatunkiIds.Contains(g.Id)).Select(g => g.Nazwa).ToListAsync();
            }
            ViewBag.ProponowaneGatunki = proponowaneGatunki;

            // 3. Cechy Szczegółowe (Odkodowywanie JSON do widoku)
            var aktualneCechy = new Dictionary<string, string>();
            foreach (var cecha in edycja.ZasobCyfrowy.CechyZasobu)
            {
                aktualneCechy[cecha.CechaKategorii.Nazwa] = cecha.Wartosc;
            }
            ViewBag.AktualneCechy = aktualneCechy;

            var proponowaneCechy = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(edycja.ProponowaneCechyJson))
            {
                var nowySlownik = System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, string[]>>(edycja.ProponowaneCechyJson);
                if (nowySlownik != null)
                {
                    foreach (var kvp in nowySlownik)
                    {
                        var nazwaCechy = await _context.CechyKategorii
                            .Where(c => c.Id == kvp.Key)
                            .Select(c => c.Nazwa)
                            .FirstOrDefaultAsync();

                        if (nazwaCechy != null)
                        {
                            var wartosciCzyste = kvp.Value.Where(v => !string.IsNullOrWhiteSpace(v)).ToList();
                            if (wartosciCzyste.Any())
                            {
                                proponowaneCechy[nazwaCechy] = string.Join(", ", wartosciCzyste);
                            }
                        }
                    }
                }
            }
            ViewBag.ProponowaneCechy = proponowaneCechy;

            // 4. Podstawowe Dane
            ViewBag.AktualnyTytul = edycja.ZasobCyfrowy.Tytul;
            ViewBag.AktualneTytulyAlternatywne = edycja.ZasobCyfrowy.TytulyAlternatywne;
            ViewBag.AktualnaOkladka = edycja.ZasobCyfrowy.SciezkaOkladki;

            var viewModel = new ModeracjaEdycjiViewModel
            {
                EdycjaId = edycja.Id,
                ZasobCyfrowyId = edycja.ZasobCyfrowyId,
                AktualnyOpis = edycja.ZasobCyfrowy.Opis,
                ProponowanyOpis = edycja.ProponowanyOpis,
                ProponowanyTytul = edycja.ProponowanyTytul,
                ProponowaneTytulyAlternatywne = edycja.ProponowaneTytulyAlternatywne,
                ProponowanaSciezkaOkladki = edycja.ProponowanaSciezkaOkladki,

                AktualneCechy = aktualneCechy,
                ProponowaneCechy = proponowaneCechy,

                ZastosujOpis = false,
                ZastosujPostacie = false,
                ZastosujTytul = false,
                ZastosujOkladke = false,
                ZastosujGatunki = false,
                ZastosujCechy = false // Wymagane dodanie w ViewModelu
            };

            return View(viewModel);
        }

        // POST: ZasobCyfrowy/Moderuj
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Moderuj(ModeracjaEdycjiViewModel model)
        {
            ModelState.Clear();

            var edycja = await _context.EdycjeZasobow.FindAsync(model.EdycjaId);

            // Ważne: Zaciągamy relację CechyZasobu, by muc je wyczyścić i nadpisać
            var zasob = await _context.ZasobyCyfrowe
                .Include(z => z.PostaciZasobu)
                .Include(z => z.GatunkiZasobu)
                .Include(z => z.CechyZasobu)
                .FirstOrDefaultAsync(z => z.Id == model.ZasobCyfrowyId);

            if (edycja == null || zasob == null) return NotFound();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                if (model.ZastosujTytul)
                {
                    if (!string.IsNullOrWhiteSpace(edycja.ProponowanyTytul))
                    {
                        zasob.Tytul = edycja.ProponowanyTytul;
                    }
                    zasob.TytulyAlternatywne = edycja.ProponowaneTytulyAlternatywne;
                }

                if (model.ZastosujOpis && !string.IsNullOrWhiteSpace(edycja.ProponowanyOpis))
                {
                    zasob.Opis = edycja.ProponowanyOpis;
                }

                if (model.ZastosujOkladke && !string.IsNullOrWhiteSpace(edycja.ProponowanaSciezkaOkladki))
                {
                    zasob.SciezkaOkladki = edycja.ProponowanaSciezkaOkladki;
                }

                if (model.ZastosujGatunki && !string.IsNullOrWhiteSpace(edycja.ProponowaneGatunkiIds))
                {
                    _context.RemoveRange(zasob.GatunkiZasobu);
                    var noweGatunkiIds = edycja.ProponowaneGatunkiIds.Split(',').Select(int.Parse);
                    foreach (var gatunekId in noweGatunkiIds)
                    {
                        zasob.GatunkiZasobu.Add(new GatunekZasobuCyfrowego { GatunekId = gatunekId });
                    }
                }

                if (model.ZastosujPostacie && !string.IsNullOrWhiteSpace(edycja.ProponowanePostacieIds))
                {
                    _context.RemoveRange(zasob.PostaciZasobu);
                    var noweIds = edycja.ProponowanePostacieIds.Split(',').Select(int.Parse);
                    foreach (var postacId in noweIds)
                    {
                        zasob.PostaciZasobu.Add(new PostacZasobu { PostacId = postacId, Rola = "Main" });
                    }
                }

                // Zapisuje zatwierdzone cechy zasobu.
                if (model.ZastosujCechy && !string.IsNullOrWhiteSpace(edycja.ProponowaneCechyJson))
                {
                    _context.RemoveRange(zasob.CechyZasobu);

                    var noweCechy = System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, string[]>>(edycja.ProponowaneCechyJson);
                    if (noweCechy != null)
                    {
                        foreach (var cecha in noweCechy)
                        {
                            var czysteWartosci = cecha.Value.Where(v => !string.IsNullOrWhiteSpace(v)).ToArray();
                            if (czysteWartosci.Length > 0)
                            {
                                zasob.CechyZasobu.Add(new CechaKategoriiZasobuCyfrowego
                                {
                                    CechaKategoriiId = cecha.Key,
                                    Wartosc = string.Join(",", czysteWartosci)
                                });
                            }
                        }
                    }
                }

                edycja.Status = Inzynierka.Models.StatusZasobu.Zatwierdzony;

                _context.Update(zasob);
                _context.Update(edycja);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: ZasobCyfrowy/Zatwierdz/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Zatwierdz(int? id)
        {
            if (id == null) return NotFound();

            var zasobCyfrowy = await _context.ZasobyCyfrowe.FindAsync(id);
            if (zasobCyfrowy == null) return NotFound();

            zasobCyfrowy.Status = Inzynierka.Models.StatusZasobu.Zatwierdzony;

            _context.Update(zasobCyfrowy);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST: ZasobCyfrowy/OdrzucEdycje/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> OdrzucEdycje(int id)
        {
            var edycja = await _context.EdycjeZasobow.FindAsync(id);

            if (edycja != null)
            {
                _context.EdycjeZasobow.Remove(edycja);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: ZasobCyfrowy/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var zasobCyfrowy = await _context.ZasobyCyfrowe
                .Include(z => z.GatunkiZasobu)
                .Include(z => z.CechyZasobu)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (zasobCyfrowy != null)
            {
                _context.GatunkiZasobow.RemoveRange(zasobCyfrowy.GatunkiZasobu);
                _context.CechyZasobow.RemoveRange(zasobCyfrowy.CechyZasobu);

                var zasobyPodrzedne = await _context.ZasobyCyfrowe
                    .Where(z => z.ZasobNadrzednyId == id)
                    .ToListAsync();

                foreach (var podrzedny in zasobyPodrzedne)
                {
                    podrzedny.ZasobNadrzednyId = null;
                }

                _context.ZasobyCyfrowe.Remove(zasobCyfrowy);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> ZaktualizujBiblioteke(int zasobId, int wartoscOceny, int statusZasobu)
        {
            if (wartoscOceny < 0 || wartoscOceny > 10 || statusZasobu < 1 || statusZasobu > 5)
                return BadRequest();

            var zasobJestWidoczny = await _context.ZasobyCyfrowe
                .AnyAsync(z => z.Id == zasobId && z.Status == StatusZasobu.Zatwierdzony);
            if (!zasobJestWidoczny)
                return NotFound();

            var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);

            var wpis = await _context.Oceny
                .FirstOrDefaultAsync(o => o.ZasobCyfrowyId == zasobId && o.UzytkownikId == userId);

            if (wpis != null)
            {
                wpis.Wartosc = wartoscOceny;
                wpis.Status = statusZasobu;
                _context.Update(wpis);
            }
            else
            {
                var nowyWpis = new Ocena
                {
                    ZasobCyfrowyId = zasobId,
                    UzytkownikId = userId,
                    Wartosc = wartoscOceny,
                    Status = statusZasobu,
                    DataWystawienia = DateTime.UtcNow
                };
                _context.Oceny.Add(nowyWpis);
            }

            await _context.SaveChangesAsync();

            var nowaSrednia = await _context.Oceny
                .Where(o => o.ZasobCyfrowyId == zasobId && o.Wartosc > 0)
                .AverageAsync(o => (double?)o.Wartosc);

            return Json(new { success = true, nowaSrednia = nowaSrednia.HasValue ? Math.Round(nowaSrednia.Value, 2).ToString("0.00") : "N/A" });
        }

        // --- METODA API DLA DYNAMICZNEGO FORMULARZA ---
        [HttpGet]
        public async Task<IActionResult> PobierzGatunkiICechy(int kategoriaId)
        {
            var gatunki = await _context.Gatunki
                .Where(g => g.KategoriaId == kategoriaId)
                .Select(g => new { id = g.Id, nazwa = g.Nazwa })
                .ToListAsync();

            var cechy = await _context.CechyKategorii
                .Where(c => c.KategoriaId == kategoriaId)
                .Select(c => new { id = c.Id, nazwa = c.Nazwa, dozwoloneWartosci = c.DozwoloneWartosci })
                .ToListAsync();

            return Json(new { gatunki, cechy });
        }

        [HttpGet]
        public async Task<IActionResult> SearchSuggestions(string term)
        {
            if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
            {
                return Json(new List<object>());
            }

            var termLower = term.Trim().ToLower();
            var slowaFrazy = termLower.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            // Dociągamy Oceny / Polubienia, żeby w razie remisu punktów sortować po popularności gier
            var wszystkieZasoby = await _context.ZasobyCyfrowe
                .Include(z => z.Kategoria)
                .Include(z => z.Oceny)
                .ToListAsync();

            var wynikiZPunktacja = wszystkieZasoby
                .Select(z => new {
                    Zasob = z,
                    Wynik = ObliczTrafienie(z.Tytul?.ToLower() ?? "", termLower, slowaFrazy)
                })
                .OrderByDescending(x => x.Wynik) // Najpierw najlepsze trafienia i literówki
                .ThenByDescending(x => x.Zasob.Oceny.Count(o => o.Wartosc > 0)) // W razie remisu - najpopularniejsze gry na górę!
                .Take(5)
                .Select(x => new {
                    id = x.Zasob.Id,
                    tytul = x.Zasob.Tytul,
                    kategoria = x.Zasob.Kategoria != null ? x.Zasob.Kategoria.Nazwa : "Inne",
                    okladka = x.Zasob.SciezkaOkladki ?? "/images/default_cover.png"
                })
                .ToList();

            return Json(wynikiZPunktacja);
        }

        private int ObliczTrafienie(string tekst, string pelnaFraza, string[] slowaFrazy)
        {
            if (string.IsNullOrWhiteSpace(tekst)) return 0;

            int punkty = 0;

            // 1. Idealne trafienie całej frazy
            if (tekst.Contains(pelnaFraza))
            {
                punkty += 100;
                if (tekst.StartsWith(pelnaFraza)) punkty += 50;
                return punkty;
            }

            var slowaTekstu = tekst.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            // 2. Oceniamy każde wpisane słowo z osobna
            foreach (var sf in slowaFrazy)
            {
                int najlepszyWynikSlowa = 0;

                foreach (var st in slowaTekstu)
                {
                    if (st == sf)
                    {
                        najlepszyWynikSlowa = Math.Max(najlepszyWynikSlowa, 50);
                    }
                    else
                    {
                        bool znalezionoMocne = false;

                        // Prawdziwa literówka (Levenshtein)
                        if (st.Length >= 3 && sf.Length >= 3)
                        {
                            int dystans = ObliczDystans(st, sf);
                            int maxBledow = sf.Length >= 5 ? 2 : 1;

                            if (dystans <= maxBledow)
                            {
                                najlepszyWynikSlowa = Math.Max(najlepszyWynikSlowa, 40);
                                znalezionoMocne = true;
                            }
                        }

                        if (!znalezionoMocne)
                        {
                            // Fragment słowa
                            if (st.Contains(sf) || sf.Contains(st))
                            {
                                najlepszyWynikSlowa = Math.Max(najlepszyWynikSlowa, 20);
                            }
                            else
                            {
                                // Punkty pocieszenia za wspólne znaki (żeby lista nigdy nie była pusta)
                                int wspolne = st.Intersect(sf).Count();
                                if (wspolne > 0)
                                {
                                    najlepszyWynikSlowa = Math.Max(najlepszyWynikSlowa, wspolne);
                                }
                            }
                        }
                    }
                }

                punkty += najlepszyWynikSlowa;
            }

            return punkty;
        }

        // Metoda pomocnicza obliczająca fizyczny dystans literówek (Algorytm Levenshteina)
        private int ObliczDystans(string a, string b)
        {
            if (string.IsNullOrEmpty(a)) return string.IsNullOrEmpty(b) ? 0 : b.Length;
            if (string.IsNullOrEmpty(b)) return a.Length;

            int n = a.Length;
            int m = b.Length;
            int[,] d = new int[n + 1, m + 1];

            for (int i = 0; i <= n; d[i, 0] = i++) { }
            for (int j = 0; j <= m; d[0, j] = j++) { }

            for (int i = 1; i <= n; i++)
            {
                for (int j = 1; j <= m; j++)
                {
                    int cost = (b[j - 1] == a[i - 1]) ? 0 : 1;
                    d[i, j] = Math.Min(
                        Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1),
                        d[i - 1, j - 1] + cost);
                }
            }
            return d[n, m];
        }


        // Pomocnicza metoda sprawdzająca czy fraza pasuje w sposób elastyczny (odporny na drobne literówki)
        private bool DajeDopasowanie(string tytul, string fraza)
        {
            // Jeśli tytul zawiera dokładnie wpisaną frazę
            if (tytul.Contains(fraza)) return true;

            // Rozbijamy frazę na pojedyncze słowa
            var slowaFrazy = fraza.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var slowaTytulu = tytul.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            // Sprawdzamy czy większość słów z wpisanej frazy ma swoje odzwierciedlenie w tytule
            int trafienia = 0;
            foreach (var sf in slowaFrazy)
            {
                if (slowaTytulu.Any(st => st.Contains(sf) || CzyPodobne(st, sf)))
                {
                    trafienia++;
                }
            }

            return trafienia >= Math.Min(1, slowaFrazy.Length);
        }

        private bool CzyPodobne(string s1, string s2)
        {
            // Prosta tolerancja na literówki (np. wspólne znaki lub zbliżona długość)
            int wspolne = s1.Intersect(s2).Count();
            return wspolne >= Math.Min(s1.Length, s2.Length) - 2 && Math.Abs(s1.Length - s2.Length) <= 2;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DodajKomentarz(int zasobCyfrowyId, string tresc, int? komentarzNadrzednyId)
        {
            if (string.IsNullOrWhiteSpace(tresc))
            {
                return RedirectToAction(nameof(Details), new { id = zasobCyfrowyId });
            }

            var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return Challenge();
            }

            if (komentarzNadrzednyId.HasValue)
            {
                var komentarzNadrzedny = await _context.Komentarze
                    .FirstOrDefaultAsync(k => k.Id == komentarzNadrzednyId.Value && k.ZasobCyfrowyId == zasobCyfrowyId);
                if (komentarzNadrzedny == null || komentarzNadrzedny.CzyUkryty)
                {
                    return RedirectToAction(nameof(Details), new { id = zasobCyfrowyId });
                }
            }

            var zasobJestPubliczny = await _context.ZasobyCyfrowe
                .AnyAsync(z => z.Id == zasobCyfrowyId && z.Status == StatusZasobu.Zatwierdzony);
            if (!zasobJestPubliczny)
                return NotFound();

            var komentarz = new Komentarz
            {
                ZasobCyfrowyId = zasobCyfrowyId,
                Tresc = tresc,
                UzytkownikId = userId!,
                DataDodania = DateTime.UtcNow,
                KomentarzNadrzednyId = komentarzNadrzednyId // Przypisanie ID rodzica
            };

            _context.Komentarze.Add(komentarz);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = zasobCyfrowyId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReagujNaKomentarz(int komentarzId, bool czyPozytywna)
        {
            if (!User.Identity!.IsAuthenticated)
                return Json(new { success = false, redirect = "/Identity/Account/Login" });

            var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);
            var komentarz = await _context.Komentarze.FirstOrDefaultAsync(k => k.Id == komentarzId);
            if (komentarz == null || komentarz.CzyUkryty)
                return Json(new { success = false, message = "Nie można ocenić ukrytego komentarza." });

            var zasobJestPubliczny = await _context.ZasobyCyfrowe
                .AnyAsync(z => z.Id == komentarz.ZasobCyfrowyId && z.Status == StatusZasobu.Zatwierdzony);
            if (!zasobJestPubliczny)
                return Json(new { success = false, message = "Ten zasób nie jest publiczny." });

            var reakcja = await _context.ReakcjeKomentarzy
                .FirstOrDefaultAsync(r => r.KomentarzId == komentarzId && r.UzytkownikId == userId);

            if (reakcja != null)
            {
                if (reakcja.CzyPozytywna == czyPozytywna)
                    _context.ReakcjeKomentarzy.Remove(reakcja); // Drugie kliknięcie w to samo usuwa głos
                else
                    reakcja.CzyPozytywna = czyPozytywna; // Zmiana zdania (z like na dislike)
            }
            else
            {
                _context.ReakcjeKomentarzy.Add(new ReakcjaKomentarza
                {
                    KomentarzId = komentarzId,
                    UzytkownikId = userId!,
                    CzyPozytywna = czyPozytywna
                });
            }

            await _context.SaveChangesAsync();

            var likes = await _context.ReakcjeKomentarzy.CountAsync(r => r.KomentarzId == komentarzId && r.CzyPozytywna);
            var dislikes = await _context.ReakcjeKomentarzy.CountAsync(r => r.KomentarzId == komentarzId && !r.CzyPozytywna);

            return Json(new { success = true, likes, dislikes });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ZglosKomentarz(int komentarzId, string powod)
        {
            if (!User.Identity!.IsAuthenticated)
            {
                return Json(new { success = false, message = "Musisz być zalogowany." });
            }

            var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);

            // 1. Sprawdzamy, czy użytkownik już czasem nie zgłosił tego samego komentarza
            var czyJuzZgloszono = await _context.ZgloszeniaNaduzycia
                .AnyAsync(z => z.KomentarzId == komentarzId && z.UzytkownikId == userId);

            if (czyJuzZgloszono)
            {
                return Json(new { success = false, message = "Już zgłosiłeś ten komentarz." });
            }

            // 2. Pobieramy komentarz, żeby dowiedzieć się, jakiej gry (ZasobCyfrowyId) dotyczy
            var komentarz = await _context.Komentarze.FindAsync(komentarzId);
            if (komentarz == null || komentarz.CzyUkryty)
            {
                return Json(new { success = false, message = "Komentarz nie istnieje lub został ukryty." });
            }

            var zasobJestPubliczny = await _context.ZasobyCyfrowe
                .AnyAsync(z => z.Id == komentarz.ZasobCyfrowyId && z.Status == StatusZasobu.Zatwierdzony);
            if (!zasobJestPubliczny)
                return Json(new { success = false, message = "Ten zasób nie jest publiczny." });

            // 3. Tworzymy i zapisujemy zgłoszenie
            var zgloszenie = new ZgloszenieNaduzycia
            {
                KomentarzId = komentarzId,
                ZasobCyfrowyId = komentarz.ZasobCyfrowyId, // Przypisujemy do konkretnej gry
                UzytkownikId = userId!,
                Powod = powod,
                CzyRozpatrzone = false
            };

            _context.ZgloszeniaNaduzycia.Add(zgloszenie);
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }
        private bool ZasobCyfrowyExists(int id)
        {
            return _context.ZasobyCyfrowe.Any(e => e.Id == id);
        }

        private async Task<bool> CzyTerminPremieryJestPoprawny(
            int kategoriaId,
            Dictionary<int, string[]>? wartosciCech)
        {
            if (wartosciCech == null || wartosciCech.Count == 0)
            {
                return true;
            }

            var idCechyDaty = await _context.CechyKategorii
                .Where(c => c.KategoriaId == kategoriaId && c.Nazwa == "Data premiery")
                .Select(c => c.Id)
                .FirstOrDefaultAsync();

            if (idCechyDaty == 0 || !wartosciCech.TryGetValue(idCechyDaty, out var terminy))
            {
                return true;
            }

            return terminy.All(termin =>
                termin == "TBA" ||
                (!string.IsNullOrWhiteSpace(termin) && termin.Length == 4 && int.TryParse(termin, out var rok) && rok > 0) ||
                !string.IsNullOrWhiteSpace(termin) &&
                DateTime.TryParseExact(
                    termin,
                    new[] { "yyyy-MM", "yyyy-MM-dd" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out _));
        }
    }
}
