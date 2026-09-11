
using Inzynierka.Data;
using Inzynierka.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

public class PostacController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public PostacController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _webHostEnvironment = webHostEnvironment;
    }

    // GET: POSTAC
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Index(string sortOrder)
    {
        // Zapisujemy aktualne sortowanie dla widoku
        ViewData["CurrentSort"] = sortOrder;

        // Pobieramy wszystkie postacie i ich przypisania do gier
        var postacie = _context.Postacie
            .Include(p => p.PostaciZasobow)
                .ThenInclude(pz => pz.ZasobCyfrowy)
            .AsQueryable();

        // NOWOŚĆ: Pobieramy wszystkie oczekujące edycje postaci (żeby wiedzieć, na których wyświetlić przycisk Moderuj)
        ViewBag.OczekujaceEdycje = await _context.EdycjePostaci
            .Where(e => e.Status == Inzynierka.Models.StatusZasobu.Oczekujacy)
            .ToListAsync();

        if (sortOrder == "wymaga_akcji")
        {
            // Wyciągamy ID postaci, które mają jakieś oczekujące edycje
            var edytowanePostacieIds = ((List<Inzynierka.Models.EdycjaPostaci>)ViewBag.OczekujaceEdycje)
                .Select(e => e.PostacId)
                .ToList();

            // Sortujemy: nowa postać, nowe przypisanie LUB nowa propozycja edycji
            postacie = postacie.Where(p =>
                p.Status == Inzynierka.Models.StatusZasobu.Oczekujacy ||
                p.PostaciZasobow.Any(pz => pz.StatusPrzypisania == Inzynierka.Models.StatusZasobu.Oczekujacy) ||
                edytowanePostacieIds.Contains(p.Id));
        }
        else
        {
            postacie = postacie.OrderBy(p => p.ImieINazwisko);
        }

        return View(await postacie.ToListAsync());
    }

    // GET: POSTACS/Details/5
    // GET: Postac/Details/5
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        // Pobieramy ID aktualnego użytkownika
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Domyślnie zakładamy, że nie jest w ulubionych
        ViewBag.IsFavorite = false;

        if (!string.IsNullOrEmpty(userId))
        {
            // Jeśli user jest zalogowany, sprawdzamy bazę
            ViewBag.IsFavorite = await _context.UlubionePostacie
                .AnyAsync(u => u.PostacId == id && u.UzytkownikId == userId);
        }
        if (id == null)
        {
            return NotFound();
        }

        // Dodajemy Include i ThenInclude, żeby dociągnąć powiązane gry!
        var postac = await _context.Postacie
            .Include(p => p.PostaciZasobow)
                .ThenInclude(pz => pz.ZasobCyfrowy)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (postac == null)
        {
            return NotFound();
        }

        return View(postac);
    }

    // GET: Postac/Create
    // Dodaliśmy parametr zasobId, żeby wiedzieć, z jakiej gry tu przyszliśmy
    [Authorize]
    public IActionResult Create(int? zasobId)
    {
        ViewBag.ZasobId = zasobId;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Create(
    [Bind("Id,ImieINazwisko,Opis")] Postac postac,
    IFormFile? zdjecie,
    int? zasobId,
    string? rola)
    {
        // Ignorujemy właściwości, których nie ma w formularzu (inaczej ASP.NET zablokuje zapis)
        ModelState.Remove("SciezkaZdjecia");
        ModelState.Remove("PostaciZasobow");

        if (ModelState.IsValid)
        {
            try
            {
                postac.Status = Inzynierka.Models.StatusZasobu.Oczekujacy;

                // 1. Obsługa zdjęcia (zapisujemy w formacie Base64 do bazy)
                if (zdjecie != null && zdjecie.Length > 0)
                {
                    using (var memoryStream = new MemoryStream())
                    {
                        await zdjecie.CopyToAsync(memoryStream);
                        byte[] imageBytes = memoryStream.ToArray();
                        string base64String = Convert.ToBase64String(imageBytes);
                        postac.SciezkaZdjecia = $"data:{zdjecie.ContentType};base64,{base64String}";
                    }
                }

                // 2. Zapisujemy postać w bazie
                _context.Add(postac);
                await _context.SaveChangesAsync();

                // 3. MAGIA UX: Dodawanie relacji, jeśli dodajemy postać z poziomu gry
                if (zasobId.HasValue && !string.IsNullOrEmpty(rola))
                {
                    var relacja = new PostacZasobu
                    {
                        ZasobCyfrowyId = zasobId.Value,
                        PostacId = postac.Id,
                        Rola = rola
                    };
                    _context.PostacieZasobow.Add(relacja);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Postać została pomyślnie zgłoszona i oczekuje na weryfikację.";

                    if (zasobId.HasValue && zasobId.Value > 0)
                    {
                        // TUTAJ JEST POPRAWKA: Wracamy do widoku Details, a nie Edit!
                        return RedirectToAction("Details", "ZasobCyfrowy", new { id = zasobId.Value });
                    }

                    // Jeśli ktoś dodawał postać prosto z Panelu, wraca na listę
                    return RedirectToAction(nameof(Index));
                }

                TempData["SuccessMessage"] = "Postać została zgłoszona i oczekuje na weryfikację przez administratora.";
                return RedirectToAction(nameof(Details), new { id = postac.Id });
            }
            catch (Exception ex)
            {
                // Koniec z Error 500! Jeśli baza rzuci błędem, wyświetlimy go na ekranie.
                TempData["ErrorMessage"] = "Wystąpił błąd podczas zapisu w bazie: " + (ex.InnerException?.Message ?? ex.Message);
            }
        }
        else
        {
            // Jeśli ModelState dalej jest zły, łapiemy nazwy błędów
            var err = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
            TempData["ErrorMessage"] = "Błąd formularza: " + err;
        }

        // Odświeżenie widoku w razie błędu – upewniamy się, że ViewBag ma ID zasobu, inaczej strona by się zepsuła
        ViewBag.ZasobId = zasobId;
        return View(postac);
    }

    // GET: POSTACS/Edit/5
    [Authorize]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        // Dociągamy powiązane gry korzystając z poprawnej nazwy: PostaciZasobow
        var postac = await _context.Postacie
            .Include(p => p.PostaciZasobow)
                .ThenInclude(pz => pz.ZasobCyfrowy)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (postac == null)
        {
            return NotFound();
        }

        // Pobieramy listę gier, do których postać JESZCZE NIE JEST przypisana
        var przypisaneGryIds = postac.PostaciZasobow.Select(pz => pz.ZasobCyfrowyId).ToList();
        ViewBag.DostepneGry = await _context.ZasobyCyfrowe
            .Where(z => !przypisaneGryIds.Contains(z.Id))
            .OrderBy(z => z.Tytul)
            .ToListAsync();

        return View(postac);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Edit(int id, [Bind("Id,ImieINazwisko,Opis")] Postac postacFormularz, IFormFile? NoweZdjecie)
    {
        if (id != postacFormularz.Id) return NotFound();

        ModelState.Remove("PostaciZasobow");
        ModelState.Remove("NoweZdjecie");
        ModelState.Remove("SciezkaZdjecia");

        if (ModelState.IsValid)
        {
            var postacWBazie = await _context.Postacie.FindAsync(id);
            if (postacWBazie == null) return NotFound();

            string? proponowaneZdjecie = null;
            if (NoweZdjecie != null && NoweZdjecie.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await NoweZdjecie.CopyToAsync(memoryStream);
                    byte[] imageBytes = memoryStream.ToArray();
                    string base64String = Convert.ToBase64String(imageBytes);
                    proponowaneZdjecie = $"data:{NoweZdjecie.ContentType};base64,{base64String}";
                }
            }

            // Dodajemy wpis do poczekalni zmian
            var edycja = new EdycjaPostaci
            {
                PostacId = postacWBazie.Id,
                UzytkownikId = User.FindFirstValue(System.Security.Claims.ClaimTypes.NameIdentifier),
                Status = Inzynierka.Models.StatusZasobu.Oczekujacy,
                DataZgloszenia = DateTime.UtcNow,
                ProponowaneImieINazwisko = postacFormularz.ImieINazwisko,
                ProponowanyOpis = postacFormularz.Opis,
                ProponowanaSciezkaZdjecia = proponowaneZdjecie
            };

            _context.EdycjePostaci.Add(edycja);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Zgłoszono propozycję edycji postaci! Oczekuje ona na akceptację moderatora.";
            return RedirectToAction(nameof(Details), new { id = postacWBazie.Id });
        }

        return View(postacFormularz);
    }

    [HttpPost]
    [Authorize] // <-- Ponownie: dostęp dla wszystkich zalogowanych, ale logika w środku robi magię
    public async Task<IActionResult> UsunPrzypisanieGry(int postacId, int zasobId)
    {
        var relacja = await _context.PostacieZasobow
            .FirstOrDefaultAsync(pz => pz.PostacId == postacId && pz.ZasobCyfrowyId == zasobId);

        if (relacja != null)
        {
            if (User.IsInRole("Admin"))
            {
                // Admin może wszystko - usuwamy trwale z bazy
                _context.PostacieZasobow.Remove(relacja);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Trwale usunięto postać z gry.";
            }
            else
            {
                // Użytkownik może usunąć TYLKO relację, która jeszcze nie została zatwierdzona (czyli anuluje swój błąd)
                if (relacja.StatusPrzypisania == Inzynierka.Models.StatusZasobu.Oczekujacy)
                {
                    _context.PostacieZasobow.Remove(relacja);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Anulowano oczekujące zgłoszenie.";
                }
                else
                {
                    // Użytkownik próbuje usunąć prawomocną postać! Blokujemy trolla.
                    TempData["ErrorMessage"] = "Tylko administrator może usunąć zweryfikowaną już postać z gry.";
                }
            }
        }

        return RedirectToAction(nameof(Edit), new { id = postacId });
    }

    [HttpPost]
    [Authorize] // <-- Usunięto Roles = "Admin", każdy zalogowany może zgłaszać
    public async Task<IActionResult> DodajPrzypisanieGry(int postacId, int zasobId, string rola)
    {
        var relacja = new Inzynierka.Models.PostacZasobu
        {
            PostacId = postacId,
            ZasobCyfrowyId = zasobId,
            Rola = string.IsNullOrEmpty(rola) ? "Main (Główna)" : rola,

            // Jeśli dodaje Admin, od razu leci na stronę główną. Jeśli zwykły user - idzie do poczekalni.
            StatusPrzypisania = User.IsInRole("Admin") ? Inzynierka.Models.StatusZasobu.Zatwierdzony : Inzynierka.Models.StatusZasobu.Oczekujacy
        };

        _context.PostacieZasobow.Add(relacja);
        await _context.SaveChangesAsync();

        if (User.IsInRole("Admin"))
        {
            TempData["SuccessMessage"] = "Przypisano i od razu zatwierdzono postać w nowej grze.";
        }
        else
        {
            TempData["SuccessMessage"] = "Zgłoszono postać do nowej gry. Oczekuje na weryfikację moderatora.";
        }

        return RedirectToAction(nameof(Edit), new { id = postacId });
    }

    // GET: POSTACS/Delete/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var postac = await _context.Postacie
            .FirstOrDefaultAsync(m => m.Id == id);
        if (postac == null)
        {
            return NotFound();
        }

        return View(postac);
    }

    // POST/GET: Postac/Zatwierdz/5
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Zatwierdz(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var postac = await _context.Postacie.FindAsync(id); // Upewnij się, że używasz poprawnej nazwy DbSet (np. Postaci lub Postacie)
        if (postac == null)
        {
            return NotFound();
        }

        postac.Status = Inzynierka.Models.StatusZasobu.Zatwierdzony;

        _context.Update(postac);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OdrzucPrzypisanie(int postacId, int zasobId)
    {
        var relacja = await _context.PostacieZasobow
            .FirstOrDefaultAsync(pz => pz.PostacId == postacId && pz.ZasobCyfrowyId == zasobId);

        if (relacja != null)
        {
            _context.PostacieZasobow.Remove(relacja);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Pomyślnie odrzucono (usunięto) błędne przypisanie do gry.";
        }

        // Wracamy do panelu postaci z włączonym filtrem
        return RedirectToAction(nameof(Index), new { sortOrder = "wymaga_akcji" });
    }

    // POST: POSTACS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var postac = await _context.Postacie.FindAsync(id);
        if (postac != null)
        {
            _context.Postacie.Remove(postac);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    // GET: Postac/SzukajAjax
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> SzukajAjax(string q)
    {
        // Jeśli użytkownik wpisał mniej niż 2 znaki, nic nie zwracamy
        if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
            return Json(new List<object>());

        // Szukamy postaci, których imię zawiera wpisany tekst i które są zatwierdzone
        var postacie = await _context.Postacie
            .Where(p => p.ImieINazwisko.ToLower().Contains(q.ToLower()) && p.Status == Inzynierka.Models.StatusZasobu.Zatwierdzony)
            .Select(p => new
            {
                id = p.Id,
                nazwa = p.ImieINazwisko,
                zdjecie = p.SciezkaZdjecia
            })
            .Take(5) // Zwracamy max 5 podpowiedzi, żeby nie zapchać ekranu
            .ToListAsync();

        return Json(postacie);
    }

    // GET: Wyświetla formularz wyboru istniejącej postaci
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> PrzypiszIstniejaca(int zasobId)
    {
        // Pobieramy tylko zatwierdzone postacie, żeby użytkownicy nie przypisywali śmieci
        var zatwierdzonePostacie = await _context.Postacie
            .Where(p => p.Status == Inzynierka.Models.StatusZasobu.Zatwierdzony)
            .OrderBy(p => p.ImieINazwisko)
            .ToListAsync();

        ViewBag.ZasobId = zasobId;
        ViewBag.PostacieList = new SelectList(zatwierdzonePostacie, "Id", "ImieINazwisko");

        return View();
    }

    // POST: Zapisuje relację w bazie
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PrzypiszIstniejaca(int zasobId, int postacId, string rola)
    {
        // Sprawdzamy czy relacja już nie istnieje, żeby ktoś nie dodał Geralta 2 razy do W3
        bool czyJuzPrzypisana = await _context.PostacieZasobow
            .AnyAsync(pz => pz.ZasobCyfrowyId == zasobId && pz.PostacId == postacId);

        if (!czyJuzPrzypisana)
        {
            var nowaRelacja = new Inzynierka.Models.PostacZasobu
            {
                ZasobCyfrowyId = zasobId,
                PostacId = postacId,
                Rola = rola
            };

            _context.PostacieZasobow.Add(nowaRelacja);
            await _context.SaveChangesAsync();
        }

        // Wracamy gładko na profil gry
        return RedirectToAction("Details", "ZasobCyfrowy", new { id = zasobId });
    }
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ZatwierdzWGrze(int postacId, int zasobId)
    {
        // 1. Zatwierdzamy samą postać (jeśli to była zupełnie nowa postać czekająca na akceptację)
        var postac = await _context.Postacie.FindAsync(postacId);
        if (postac != null && postac.Status == Inzynierka.Models.StatusZasobu.Oczekujacy)
        {
            postac.Status = Inzynierka.Models.StatusZasobu.Zatwierdzony;
        }

        // 2. Zatwierdzamy przypisanie (relację) do tej konkretnej gry
        var relacja = await _context.PostacieZasobow
            .FirstOrDefaultAsync(pz => pz.PostacId == postacId && pz.ZasobCyfrowyId == zasobId);

        if (relacja != null && relacja.StatusPrzypisania == Inzynierka.Models.StatusZasobu.Oczekujacy)
        {
            relacja.StatusPrzypisania = Inzynierka.Models.StatusZasobu.Zatwierdzony;
        }

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Pomyślnie zatwierdzono postać i jej przypisanie do tego zasobu.";

        // Wracamy na stronę gry
        return RedirectToAction("Details", "ZasobCyfrowy", new { id = zasobId });
    }
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Weryfikuj(int? id)
    {
        if (id == null) return NotFound();

        var postac = await _context.Postacie
            .Include(p => p.PostaciZasobow)
                .ThenInclude(pz => pz.ZasobCyfrowy)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (postac == null) return NotFound();

        return View(postac);
    }
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> OdrzucZmianyPostaci(int id)
    {
        var postac = await _context.Postacie.FindAsync(id);
        if (postac == null) return NotFound();

        // Możemy np. zresetować status do zatwierdzonego (uznać, że zmiany zostały odrzucone, a postać zostaje w starej wersji)
        // Jeśli to była całkowicie nowa postać i ją odrzucasz całkowicie, od tego masz przycisk Delete. 
        // Tutaj zakładamy cofnięcie statusu oczekiwania:
        postac.Status = Inzynierka.Models.StatusZasobu.Zatwierdzony;

        // Ewentualnie możesz też wyczyścić niezatwierdzony opis/zdjęcie, jeśli trzymasz historię. 
        // W tej architekturze po prostu zatwierdzamy status, a administrator może też wejść w Edit i poprawić ręcznie.

        await _context.SaveChangesAsync();
        TempData["SuccessMessage"] = "Odrzucono zgłoszone zmiany postaci.";

        return RedirectToAction(nameof(Index), new { sortOrder = "wymaga_akcji" });
    }
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ZatwierdzPrzypisanie(int postacId, int zasobId)
    {
        var relacja = await _context.PostacieZasobow
            .FirstOrDefaultAsync(pz => pz.PostacId == postacId && pz.ZasobCyfrowyId == zasobId);

        if (relacja != null)
        {
            relacja.StatusPrzypisania = Inzynierka.Models.StatusZasobu.Zatwierdzony;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Pomyślnie zatwierdzono przypisanie do gry.";
        }

        // Wracamy do panelu postaci z włączonym filtrem, żeby zachować wygodę moderacji
        return RedirectToAction(nameof(Index), new { sortOrder = "wymaga_akcji" });
    }
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Moderuj(int id) // id to ID z tabeli EdycjaPostaci
    {
        var edycja = await _context.EdycjePostaci
            .Include(e => e.Postac)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (edycja == null || edycja.Postac == null) return NotFound();

        var vm = new Inzynierka.ViewModels.ModeracjaEdycjiPostaciViewModel
        {
            EdycjaId = edycja.Id,
            PostacId = edycja.PostacId,
            AktualneImieINazwisko = edycja.Postac.ImieINazwisko,
            ProponowaneImieINazwisko = edycja.ProponowaneImieINazwisko,
            AktualnyOpis = edycja.Postac.Opis,
            ProponowanyOpis = edycja.ProponowanyOpis,
            AktualnaSciezkaZdjecia = edycja.Postac.SciezkaZdjecia,
            ProponowanaSciezkaZdjecia = edycja.ProponowanaSciezkaZdjecia
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Moderuj(Inzynierka.ViewModels.ModeracjaEdycjiPostaciViewModel model)
    {
        var edycja = await _context.EdycjePostaci.FindAsync(model.EdycjaId);
        var postac = await _context.Postacie.FindAsync(model.PostacId);

        if (edycja == null || postac == null) return NotFound();

        // 1. Zastosowanie zaznaczonych zmian
        if (model.ZastosujImieINazwisko && !string.IsNullOrWhiteSpace(edycja.ProponowaneImieINazwisko))
            postac.ImieINazwisko = edycja.ProponowaneImieINazwisko;

        if (model.ZastosujOpis && !string.IsNullOrWhiteSpace(edycja.ProponowanyOpis))
            postac.Opis = edycja.ProponowanyOpis;

        if (model.ZastosujZdjecie && !string.IsNullOrWhiteSpace(edycja.ProponowanaSciezkaZdjecia))
            postac.SciezkaZdjecia = edycja.ProponowanaSciezkaZdjecia;

        // 2. Zamknięcie edycji (Oznaczamy jako zatwierdzona)
        edycja.Status = Inzynierka.Models.StatusZasobu.Zatwierdzony;

        _context.Update(postac);
        _context.Update(edycja);
        await _context.SaveChangesAsync();

        TempData["SuccessMessage"] = "Zmiany w postaci zostały zastosowane!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> OdrzucEdycje(int id)
    {
        var edycja = await _context.EdycjePostaci.FindAsync(id);
        if (edycja != null)
        {
            _context.EdycjePostaci.Remove(edycja);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Odrzucono (usunięto) zgłoszoną edycję postaci.";
        }
        return RedirectToAction(nameof(Index));
    }
    [HttpPost]
    [Authorize] // Tylko zalogowani mogą dodawać do ulubionych
    public async Task<IActionResult> ToggleUlubione(int postacId)
    {
        // Pobieramy ID aktualnie zalogowanego użytkownika
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrEmpty(userId))
        {
            return Json(new { success = false, message = "Musisz być zalogowany." });
        }

        // Sprawdzamy, czy ta postać jest już w ulubionych tego użytkownika
        var istniejaceUlubione = await _context.UlubionePostacie
            .FirstOrDefaultAsync(u => u.PostacId == postacId && u.UzytkownikId == userId);

        bool czyDodano;

        if (istniejaceUlubione != null)
        {
            // Jeśli już jest, to usuwamy (Okliknięcie serduszka)
            _context.UlubionePostacie.Remove(istniejaceUlubione);
            czyDodano = false;
        }
        else
        {
            // Jeśli nie ma, to dodajemy
            // Wewnątrz metody ToggleUlubione, w sekcji "else":
            var noweUlubione = new UlubionaPostac
            {
                PostacId = postacId,
                UzytkownikId = userId,
                DataDodania = DateTime.UtcNow // <-- TUTAJ ZMIANA
            };
            _context.UlubionePostacie.Add(noweUlubione);
            czyDodano = true;
        }

        await _context.SaveChangesAsync();

        // Zwracamy wynik w formacie JSON dla naszego skryptu AJAX na stronie
        return Json(new { success = true, isFavorite = czyDodano });
    }
    // GET: /Postac/Ranking
    public async Task<IActionResult> Ranking(string kategoria = "GRA")
    {
        ViewBag.Kategoria = kategoria.ToUpper();

        var postacie = await _context.Postacie
            .Include(p => p.UlubionePostacie)
            .Include(p => p.PostaciZasobow)
                .ThenInclude(pz => pz.ZasobCyfrowy)
                    .ThenInclude(z => z.Kategoria)
            // POPRAWKA: Dodano warunek sprawdzający czy postać jest zatwierdzona
            .Where(p => p.Status == Inzynierka.Models.StatusZasobu.Zatwierdzony &&
                        p.PostaciZasobow.Any(pz => pz.ZasobCyfrowy.Kategoria.Nazwa.ToUpper() == kategoria.ToUpper()))
            .OrderByDescending(p => p.UlubionePostacie.Count)
            .Take(100)
            .ToListAsync();

        return View(postacie);
    }

    [HttpGet]
    public async Task<IActionResult> SearchCharacterSuggestions(string term, string kategoria = "GRA")
    {
        if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
        {
            return Json(new List<object>());
        }

        var termLower = term.Trim().ToLower();
        var slowaFrazy = termLower.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var wszystkiePostacie = await _context.Postacie
            .Include(p => p.UlubionePostacie)
            .Include(p => p.PostaciZasobow)
                .ThenInclude(pz => pz.ZasobCyfrowy)
                    .ThenInclude(z => z.Kategoria)
            // POPRAWKA: To samo zabezpieczenie dla wyszukiwarki Ajax
            .Where(p => p.Status == Inzynierka.Models.StatusZasobu.Zatwierdzony &&
                        p.PostaciZasobow.Any(pz => pz.ZasobCyfrowy.Kategoria.Nazwa.ToUpper() == kategoria.ToUpper()))
            .ToListAsync();

        var wynikiZPunktacja = wszystkiePostacie
            .Select(p => new {
                Postac = p,
                PunktyImie = ObliczTrafienie(p.ImieINazwisko?.ToLower() ?? "", termLower, slowaFrazy),
                PunktyGra = p.PostaciZasobow.Max(pz => ObliczTrafienie(pz.ZasobCyfrowy.Tytul?.ToLower() ?? "", termLower, slowaFrazy))
            })
            .Select(x => new {
                x.Postac,
                Wynik = Math.Max(x.PunktyImie, x.PunktyGra)
            })
            .OrderByDescending(x => x.Wynik)
            .ThenByDescending(x => x.Postac.UlubionePostacie.Count)
            .Take(5)
            .Select(x => new {
                id = x.Postac.Id,
                tytul = x.Postac.ImieINazwisko,
                gra = x.Postac.PostaciZasobow.FirstOrDefault(pz => pz.ZasobCyfrowy.Kategoria.Nazwa.ToUpper() == kategoria.ToUpper())?.ZasobCyfrowy.Tytul,
                okladka = x.Postac.SciezkaZdjecia ?? "/images/default_cover.png"
            })
            .ToList();

        return Json(wynikiZPunktacja);
    }

    [HttpGet]
    public async Task<IActionResult> SearchCharacterSuggestions(string term, string kategoria = "GRA")
    {
        if (string.IsNullOrWhiteSpace(term) || term.Length < 2)
        {
            return Json(new List<object>());
        }

        var termLower = term.Trim().ToLower();
        var slowaFrazy = termLower.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        // DODANO: Include(p => p.UlubionePostacie) żeby móc sortować po popularności w razie remisu punktów
        var wszystkiePostacie = await _context.Postacie
            .Include(p => p.UlubionePostacie)
            .Include(p => p.PostaciZasobow)
                .ThenInclude(pz => pz.ZasobCyfrowy)
                    .ThenInclude(z => z.Kategoria)
            .Where(p => p.PostaciZasobow.Any(pz => pz.ZasobCyfrowy.Kategoria.Nazwa.ToUpper() == kategoria.ToUpper()))
            .ToListAsync();

        var wynikiZPunktacja = wszystkiePostacie
            .Select(p => new {
                Postac = p,
                PunktyImie = ObliczTrafienie(p.ImieINazwisko?.ToLower() ?? "", termLower, slowaFrazy),
                PunktyGra = p.PostaciZasobow.Max(pz => ObliczTrafienie(pz.ZasobCyfrowy.Tytul?.ToLower() ?? "", termLower, slowaFrazy))
            })
            .Select(x => new {
                x.Postac,
                Wynik = Math.Max(x.PunktyImie, x.PunktyGra)
            })
            // ZMIANA: Usunięto .Where(x => x.Wynik > 0), żeby ZAWSZE coś wyświetlić
            .OrderByDescending(x => x.Wynik) // Najpierw sortujemy po wyniku dopasowania...
            .ThenByDescending(x => x.Postac.UlubionePostacie.Count) // ...a jeśli nikt nie pasuje idealnie, pokazujemy najpopularniejszych!
            .Take(5)
            .Select(x => new {
                id = x.Postac.Id,
                tytul = x.Postac.ImieINazwisko,
                gra = x.Postac.PostaciZasobow.FirstOrDefault(pz => pz.ZasobCyfrowy.Kategoria.Nazwa.ToUpper() == kategoria.ToUpper())?.ZasobCyfrowy.Tytul,
                okladka = x.Postac.SciezkaZdjecia ?? "/images/default_cover.png"
            })
            .ToList();

        return Json(wynikiZPunktacja);
    }
    private int ObliczTrafienie(string tekst, string pelnaFraza, string[] slowaFrazy)
    {
        if (string.IsNullOrWhiteSpace(tekst)) return 0;

        int punkty = 0;

        // 1. Idealne trafienie
        if (tekst.Contains(pelnaFraza))
        {
            punkty += 100;
            if (tekst.StartsWith(pelnaFraza)) punkty += 50;
            return punkty;
        }

        var slowaTekstu = tekst.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        // 2. Oceniamy każde wpisane słowo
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

                    // Sprawdzamy czy to prawdziwa literówka
                    if (st.Length >= 3 && sf.Length >= 3)
                    {
                        int dystans = ObliczDystans(st, sf);
                        int maxBledow = sf.Length >= 5 ? 2 : 1;

                        if (dystans <= maxBledow)
                        {
                            najlepszyWynikSlowa = Math.Max(najlepszyWynikSlowa, 40); // 40 punktów dla literówki
                            znalezionoMocne = true;
                        }
                    }

                    if (!znalezionoMocne)
                    {
                        // Sprawdzamy, czy to fragment większego słowa
                        if (st.Contains(sf) || sf.Contains(st))
                        {
                            najlepszyWynikSlowa = Math.Max(najlepszyWynikSlowa, 20); // 20 punktów za fragment
                        }
                        else
                        {
                            // "PUNKTY POCIESZENIA" - wyłapujemy cokolwiek!
                            int wspolne = st.Intersect(sf).Count();
                            // Dajemy mikro-punkty (od 1 do maksymalnie kilku). 
                            // To nigdy nie wyprzedzi fragmentu (20 pkt) ani literówki (40 pkt), 
                            // ale sprawi, że podobnie brzmiące bzdury wylecą wyżej niż nic nie znaczące!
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
    // Metoda pomocnicza obliczająca fizyczną liczbę zmian (literówek) między słowami (Algorytm Levenshteina)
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
    private bool PostacExists(int? id)
    {
        return _context.Postacie.Any(e => e.Id == id);
    }
}
