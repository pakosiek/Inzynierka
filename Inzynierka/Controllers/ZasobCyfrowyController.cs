using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Inzynierka.Data;
using Inzynierka.Models;
using Inzynierka.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace Inzynierka.Controllers
{
    public class ZasobCyfrowyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ZasobCyfrowyController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        // GET: ZasobCyfrowy
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            // 1. Pobieramy listę wszystkich gier (tak jak było)
            var zasoby = _context.ZasobyCyfrowe
                .Include(z => z.Kategoria)
                .Include(z => z.ZasobNadrzedny)
                .Include(z => z.Uzytkownik);

            // 2. NOWOŚĆ: Pobieramy propozycje edycji, które czekają na akceptację i wysyłamy do widoku
            ViewBag.OczekujaceEdycje = await _context.EdycjeZasobow
                .Include(e => e.ZasobCyfrowy)
                .Include(e => e.Uzytkownik)
                .Where(e => e.Status == Inzynierka.Models.StatusZasobu.Oczekujacy)
                .ToListAsync();

            return View(await zasoby.ToListAsync());
        }

        // GET: ZasobCyfrowy/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zasobCyfrowy = await _context.ZasobyCyfrowe
            .Include(z => z.Kategoria)
            .Include(z => z.ZasobNadrzedny)
            .Include(z => z.GatunkiZasobu).ThenInclude(gz => gz.Gatunek)
            .Include(z => z.CechyZasobu).ThenInclude(cz => cz.CechaKategorii)
            .Include(z => z.PostaciZasobu.Where(pz => pz.Postac.Status == Inzynierka.Models.StatusZasobu.Zatwierdzony))
                .ThenInclude(pz => pz.Postac)
            .FirstOrDefaultAsync(m => m.Id == id);

            if (zasobCyfrowy == null)
            {
                return NotFound();
            }
            // 1. Obliczanie ogólnej średniej do wyświetlacza
            var srednia = await _context.Oceny
                .Where(o => o.ZasobCyfrowyId == id && o.Wartosc > 0)
                .AverageAsync(o => (double?)o.Wartosc);

            ViewBag.SredniaOcen = srednia.HasValue ? Math.Round(srednia.Value, 2).ToString("0.00") : "N/A";

            // 2. Pobieranie aktualnej oceny i statusu dla zalogowanego użytkownika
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
            // Zmieniamy nazwę w ViewBag, żeby nie gryzła się z modelem!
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

            // Reszta kodu zostaje dokładnie taka sama jak była!
            if (ModelState.IsValid)
            {
                if (okladka != null && okladka.Length > 0)
                {
                    // 1. Tworzymy folder 'images/okladki' w wwwroot, jeśli go nie ma
                    var folderDocelowy = Path.Combine(_webHostEnvironment.WebRootPath, "images", "okladki");
                    if (!Directory.Exists(folderDocelowy))
                    {
                        Directory.CreateDirectory(folderDocelowy);
                    }

                    // 2. Generujemy unikalną nazwę (żeby pliki o tej samej nazwie się nie nadpisały)
                    var unikalnaNazwa = Guid.NewGuid().ToString() + "_" + Path.GetFileName(okladka.FileName);
                    var pelnaSciezka = Path.Combine(folderDocelowy, unikalnaNazwa);

                    // 3. Kopiujemy plik fizycznie na dysk serwera
                    using (var stream = new FileStream(pelnaSciezka, FileMode.Create))
                    {
                        await okladka.CopyToAsync(stream);
                    }

                    // 4. Do bazy zapisujemy tylko relatywną ścieżkę do pliku
                    zasobCyfrowy.SciezkaOkladki = "/images/okladki/" + unikalnaNazwa;
                }
                if (WybraneGatunki != null && WybraneGatunki.Length > 0)
                {
                    foreach (var gatunekId in WybraneGatunki)
                    {
                        zasobCyfrowy.GatunkiZasobu.Add(new GatunekZasobuCyfrowego
                        {
                            GatunekId = gatunekId
                        });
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
                // Ustawiamy komunikat, który "przeżyje" jedno przeładowanie strony
                TempData["SuccessMessage"] = "Zgłoszenie nowej gry zostało wysłane i oczekuje na zatwierdzenie przez administratora.";

                // Odsyłamy do kontrolera Katalog i akcji Gry (lub Lista, w zależności co masz jako główną)
                return RedirectToAction("Index", "Home");
            }

            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa", zasobCyfrowy.KategoriaId);
            ViewBag.ZasobyNadrzedneList = new SelectList(_context.ZasobyCyfrowe, "Id", "Tytul", zasobCyfrowy.ZasobNadrzednyId);
            return View(zasobCyfrowy);
        }

        // GET: ZasobCyfrowy/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zasobCyfrowy = await _context.ZasobyCyfrowe
                .Include(z => z.GatunkiZasobu)
                .Include(z => z.CechyZasobu)
                .Include(z => z.PostaciZasobu).ThenInclude(pz => pz.Postac)
                .FirstOrDefaultAsync(m => m.Id == id);  
            if (zasobCyfrowy == null)
            {
                return NotFound();
            }
            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa", zasobCyfrowy.KategoriaId);
            ViewBag.ZasobyNadrzedneList = new SelectList(_context.ZasobyCyfrowe, "Id", "Tytul", zasobCyfrowy.ZasobNadrzednyId);
            return View(zasobCyfrowy);
        }

        // POST: ZasobCyfrowy/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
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
            if (id != zasobCyfrowy.Id)
            {
                return NotFound();
            }

            // 1. Oczyszczamy walidację dla relacji
            ModelState.Remove("Kategoria");
            ModelState.Remove("Uzytkownik");
            ModelState.Remove("ZasobNadrzedny");
            ModelState.Remove("GatunkiZasobu");
            ModelState.Remove("CechyZasobu");

            if (ModelState.IsValid)
            {
                try
                {
                    var zasobWBazie = await _context.ZasobyCyfrowe.FirstOrDefaultAsync(z => z.Id == id);
                    if (zasobWBazie == null) return NotFound();

                    // 1. Zapisujemy ewentualną nową okładkę na dysk, ale NIE przypisujemy jej jeszcze do gry!
                    string? proponowanaSciezkaOkladki = null;
                    if (okladka != null && okladka.Length > 0)
                    {
                        var folderDocelowy = Path.Combine(_webHostEnvironment.WebRootPath, "images", "okladki");
                        if (!Directory.Exists(folderDocelowy)) Directory.CreateDirectory(folderDocelowy);

                        var unikalnaNazwa = Guid.NewGuid().ToString() + "_" + Path.GetFileName(okladka.FileName);
                        var pelnaSciezka = Path.Combine(folderDocelowy, unikalnaNazwa);

                        using (var stream = new FileStream(pelnaSciezka, FileMode.Create))
                        {
                            await okladka.CopyToAsync(stream);
                        }
                        proponowanaSciezkaOkladki = "/images/okladki/" + unikalnaNazwa;
                    }

                    // 2. Przygotowujemy zaznaczone ID gatunków jako string (łatwe do przechowania w tabeli-cień)
                    string? proponowaneGatunki = WybraneGatunki != null && WybraneGatunki.Length > 0
                        ? string.Join(",", WybraneGatunki)
                        : null;

                    // 3. ZOSTIWIAMY zasobWBazie CAŁKOWICIE W SPOKOJU. Tworzymy wyłącznie propozycję.
                    var propozycja = new EdycjaZasobu
                    {
                        ZasobCyfrowyId = zasobWBazie.Id,
                        UzytkownikId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier),
                        Status = Inzynierka.Models.StatusZasobu.Oczekujacy,
                        DataZgloszenia = DateTime.Now,

                        // Pola, które już obsługiwałeś
                        ProponowanyOpis = zasobCyfrowy.Opis,
                        ProponowanePostacieIds = ProponowanePostacieIds,

                        // NOWE pola przejmujące resztę edytowanych danych
                        ProponowanyTytul = zasobCyfrowy.Tytul,
                        ProponowaneTytulyAlternatywne = zasobCyfrowy.TytulyAlternatywne,
                        ProponowanaSciezkaOkladki = proponowanaSciezkaOkladki,
                        ProponowaneGatunkiIds = proponowaneGatunki
                    };

                    _context.EdycjeZasobow.Add(propozycja);

                    // Zapisujemy TYLKO propozycję. Główny zasób zostaje nieruszony.
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Twoja propozycja edycji została wysłana do akceptacji!";
                }
                catch (Exception)
                {
                }

                return RedirectToAction("Details", new { id = zasobCyfrowy.Id });
            }

            // Jeśli coś by poszło nie tak (np. błąd walidacji), wracamy do formularza
            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa", zasobCyfrowy.KategoriaId);
            ViewBag.ZasobyNadrzedneList = new SelectList(_context.ZasobyCyfrowe, "Id", "Tytul", zasobCyfrowy.ZasobNadrzednyId);
            return View(zasobCyfrowy);
        }


        // GET: ZasobCyfrowy/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Dociągamy powiązane tabele, żeby użytkownik widział pełne podsumowanie przed usunięciem
            var zasobCyfrowy = await _context.ZasobyCyfrowe
                .Include(z => z.Kategoria)
                .Include(z => z.ZasobNadrzedny)
                .Include(z => z.GatunkiZasobu)
                    .ThenInclude(gz => gz.Gatunek)
                .Include(z => z.CechyZasobu)
                    .ThenInclude(cz => cz.CechaKategorii)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (zasobCyfrowy == null)
            {
                return NotFound();
            }

            return View(zasobCyfrowy);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Moderuj(int id)
        {
            var edycja = await _context.EdycjeZasobow
                .Include(e => e.ZasobCyfrowy)
                    .ThenInclude(z => z.PostaciZasobu) // Dociągamy obecne powiązania
                        .ThenInclude(pz => pz.Postac)  // Dociągamy szczegóły postaci
                .FirstOrDefaultAsync(e => e.Id == id);

            if (edycja == null || edycja.ZasobCyfrowy == null)
                return NotFound("Nie znaleziono propozycji edycji lub powiązanej gry.");

            // 1. Wyciągamy nazwy aktualnych postaci w grze
            ViewBag.AktualnePostacie = edycja.ZasobCyfrowy.PostaciZasobu
                .Select(pz => pz.Postac.ImieINazwisko)
                .ToList();

            // 2. Rozbijamy stringa z propozycjami (np. "1,4,5") i szukamy ich w bazie
            var proponowanePostacie = new List<string>();
            if (!string.IsNullOrWhiteSpace(edycja.ProponowanePostacieIds))
            {
                // Rozbijamy tekst po przecinku na tablicę liczb (IDków)
                var noweIds = edycja.ProponowanePostacieIds.Split(',').Select(int.Parse).ToList();

                // Wyciągamy z bazy imiona postaci o tych ID
                proponowanePostacie = await _context.Postacie
                    .Where(p => noweIds.Contains(p.Id))
                    .Select(p => p.ImieINazwisko)
                    .ToListAsync();
            }
            ViewBag.ProponowanePostacie = proponowanePostacie;

            var viewModel = new ModeracjaEdycjiViewModel
            {
                EdycjaId = edycja.Id,
                ZasobCyfrowyId = edycja.ZasobCyfrowyId,
                AktualnyOpis = edycja.ZasobCyfrowy.Opis,
                ProponowanyOpis = edycja.ProponowanyOpis,
                ZastosujOpis = false,
                ZastosujPostacie = false
            };

            return View(viewModel);
        }
        // POST: ZasobCyfrowy/Moderuj
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Moderuj(ModeracjaEdycjiViewModel model)
        {
            // Zdejmujemy blokadę walidacji! Interesują nas tylko checkboxy i ID.
            ModelState.Clear();

            var edycja = await _context.EdycjeZasobow.FindAsync(model.EdycjaId);

            // WAŻNE: Dodaliśmy Include(z => z.GatunkiZasobu), żeby móc je wyczyścić przed nadpisaniem
            var zasob = await _context.ZasobyCyfrowe
                .Include(z => z.PostaciZasobu)
                .Include(z => z.GatunkiZasobu)
                .FirstOrDefaultAsync(z => z.Id == model.ZasobCyfrowyId);

            if (edycja == null || zasob == null) return NotFound();

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Akceptacja Tytułów
                if (model.ZastosujTytul)
                {
                    if (!string.IsNullOrWhiteSpace(edycja.ProponowanyTytul))
                    {
                        zasob.Tytul = edycja.ProponowanyTytul;
                    }

                    // Tytuły alternatywne mogą być puste (jeśli user je skasował w edycji)
                    zasob.TytulyAlternatywne = edycja.ProponowaneTytulyAlternatywne;
                }

                // 2. Akceptacja Opisu
                if (model.ZastosujOpis && !string.IsNullOrWhiteSpace(edycja.ProponowanyOpis))
                {
                    zasob.Opis = edycja.ProponowanyOpis;
                }

                // 3. Akceptacja Okładki
                if (model.ZastosujOkladke && !string.IsNullOrWhiteSpace(edycja.ProponowanaSciezkaOkladki))
                {
                    // Usuwamy starą okładkę z fizycznego dysku serwera
                    if (!string.IsNullOrEmpty(zasob.SciezkaOkladki))
                    {
                        var staraSciezka = Path.Combine(_webHostEnvironment.WebRootPath, zasob.SciezkaOkladki.TrimStart('/', '\\'));
                        if (System.IO.File.Exists(staraSciezka))
                        {
                            System.IO.File.Delete(staraSciezka);
                        }
                    }
                    // Przypisujemy nową ścieżkę do bazy
                    zasob.SciezkaOkladki = edycja.ProponowanaSciezkaOkladki;
                }

                // 4. Akceptacja Gatunków
                if (model.ZastosujGatunki && !string.IsNullOrWhiteSpace(edycja.ProponowaneGatunkiIds))
                {
                    // Usuwamy stare powiązania
                    _context.RemoveRange(zasob.GatunkiZasobu);

                    // Dodajemy nowe
                    var noweGatunkiIds = edycja.ProponowaneGatunkiIds.Split(',').Select(int.Parse);
                    foreach (var gatunekId in noweGatunkiIds)
                    {
                        zasob.GatunkiZasobu.Add(new GatunekZasobuCyfrowego
                        {
                            GatunekId = gatunekId
                        });
                    }
                }

                // 5. Akceptacja Postaci
                if (model.ZastosujPostacie && !string.IsNullOrWhiteSpace(edycja.ProponowanePostacieIds))
                {
                    // Usuwamy stare powiązania
                    _context.RemoveRange(zasob.PostaciZasobu);

                    // Dodajemy nowe postacie z "koszyka"
                    var noweIds = edycja.ProponowanePostacieIds.Split(',').Select(int.Parse);
                    foreach (var postacId in noweIds)
                    {
                        zasob.PostaciZasobu.Add(new PostacZasobu
                        {
                            PostacId = postacId,
                            Rola = "Main"
                        });
                    }
                }

                // Oznaczamy edycję jako zatwierdzoną
                edycja.Status = Inzynierka.Models.StatusZasobu.Zatwierdzony;

                _context.Update(zasob);
                _context.Update(edycja);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                // SUKCES! Przenosimy Cię z powrotem do głównego Panelu (Index)
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                return RedirectToAction(nameof(Index));
            }
        }

        // POST/GET: ZasobCyfrowy/Zatwierdz/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Zatwierdz(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zasobCyfrowy = await _context.ZasobyCyfrowe.FindAsync(id);
            if (zasobCyfrowy == null)
            {
                return NotFound();
            }

            // Zmiana statusu na zatwierdzony
            zasobCyfrowy.Status = Inzynierka.Models.StatusZasobu.Zatwierdzony;

            _context.Update(zasobCyfrowy);
            await _context.SaveChangesAsync();

            // Po zapisaniu odświeżamy stronę tabeli (Index)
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
                // Usuwamy odrzuconą propozycję z bazy, żeby nie zaśmiecała kolejki
                _context.EdycjeZasobow.Remove(edycja);
                await _context.SaveChangesAsync();
            }

            // Wracamy do panelu Admina
            return RedirectToAction(nameof(Index));
        }

        // POST: ZasobCyfrowy/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // 1. Zamiast samego FindAsync, dociągamy zasób razem z jego gatunkami i cechami
            var zasobCyfrowy = await _context.ZasobyCyfrowe
                .Include(z => z.GatunkiZasobu)
                .Include(z => z.CechyZasobu)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (zasobCyfrowy != null)
            {
                // 2. Najpierw ręcznie usuwamy wpisy z tabel łączących (Cechy i Gatunki)
                _context.GatunkiZasobow.RemoveRange(zasobCyfrowy.GatunkiZasobu);
                _context.CechyZasobow.RemoveRange(zasobCyfrowy.CechyZasobu);

                // 3. Zabezpieczenie zasobów podrzędnych! 
                // (np. jeśli usuwasz Wiedźmina 3, to dodatek "Serce z Kamienia" nie może mieć już go jako rodzica)
                var zasobyPodrzedne = await _context.ZasobyCyfrowe
                    .Where(z => z.ZasobNadrzednyId == id)
                    .ToListAsync();

                foreach (var podrzedny in zasobyPodrzedne)
                {
                    podrzedny.ZasobNadrzednyId = null; // Odpinamy relację zamiast usuwać dodatek
                }

                // 4. Skoro baza jest "wyczyszczona" z relacji, możemy bezpiecznie usunąć główny zasób
                _context.ZasobyCyfrowe.Remove(zasobCyfrowy);

                // 5. Zapisujemy wszystkie operacje (Entity Framework sam załatwi to w jednej transakcji)
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [Authorize] // Tylko zalogowani mogą oceniać i dodawać do listy
        public async Task<IActionResult> ZaktualizujBiblioteke(int zasobId, int wartoscOceny, int statusZasobu)
        {
            var userId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier);

            var wpis = await _context.Oceny
                .FirstOrDefaultAsync(o => o.ZasobCyfrowyId == zasobId && o.UzytkownikId == userId);

            if (wpis != null)
            {
                // Aktualizujemy istniejący wpis (status i ocena)
                wpis.Wartosc = wartoscOceny;
                wpis.Status = statusZasobu;
                _context.Update(wpis);
            }
            else
            {
                // Nowy wpis na liście użytkownika
                var nowyWpis = new Ocena
                {
                    ZasobCyfrowyId = zasobId,
                    UzytkownikId = userId,
                    Wartosc = wartoscOceny,
                    Status = statusZasobu,
                    DataWystawienia = DateTime.Now
                };
                _context.Oceny.Add(nowyWpis);
            }

            await _context.SaveChangesAsync();

            // Obliczamy nową średnią (liczymy tylko oceny większe od 0, żeby status "Plan to play" z oceną 0 nie psuł średniej!)
            var nowaSrednia = await _context.Oceny
                .Where(o => o.ZasobCyfrowyId == zasobId && o.Wartosc > 0)
                .AverageAsync(o => (double?)o.Wartosc);

            return Json(new { success = true, nowaSrednia = nowaSrednia.HasValue ? Math.Round(nowaSrednia.Value, 2).ToString("0.00") : "N/A" });
        }
        // --- METODA API DLA DYNAMICZNEGO FORMULARZA ---
        [HttpGet]
        public async Task<IActionResult> PobierzGatunkiICechy(int kategoriaId)
        {
            // Zauważ małe litery w selekcie: id = g.Id, nazwa = g.Nazwa
            // Dzięki temu JavaScript (który rozróżnia wielkość liter) na 100% to odczyta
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
        private bool ZasobCyfrowyExists(int id)
        {
            return _context.ZasobyCyfrowe.Any(e => e.Id == id);
        }
    }
}
