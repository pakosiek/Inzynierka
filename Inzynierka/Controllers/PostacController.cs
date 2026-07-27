
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inzynierka.Models;
using Inzynierka.Data;
using Microsoft.AspNetCore.Authorization;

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
    public async Task<IActionResult> Index()    
    {
        var postacie = await _context.Postacie
            .Include(p => p.PostaciZasobow)
                .ThenInclude(pz => pz.ZasobCyfrowy)
            .ToListAsync();

        return View(postacie);
    }

    // GET: POSTACS/Details/5
    // GET: Postac/Details/5
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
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

    // POST: Postac/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Create(
        [Bind("Id,ImieINazwisko,Opis")] Postac postac,
        IFormFile? zdjecie,
        int? zasobId,
        string? rola) // rola np. "Main" albo "Supporting"
    {
        if (ModelState.IsValid)
        {
            postac.Status = Inzynierka.Models.StatusZasobu.Oczekujacy;
            // 1. Obsługa zdjęcia (zapisujemy w folderze images/postacie)
            if (zdjecie != null && zdjecie.Length > 0)
            {
                var folderDocelowy = Path.Combine(_webHostEnvironment.WebRootPath, "images", "postacie");
                if (!Directory.Exists(folderDocelowy)) Directory.CreateDirectory(folderDocelowy);

                var unikalnaNazwa = Guid.NewGuid().ToString() + "_" + Path.GetFileName(zdjecie.FileName);
                var pelnaSciezka = Path.Combine(folderDocelowy, unikalnaNazwa);

                using (var stream = new FileStream(pelnaSciezka, FileMode.Create))
                {
                    await zdjecie.CopyToAsync(stream);
                }
                postac.SciezkaZdjecia = "/images/postacie/" + unikalnaNazwa;
            }

            // 2. Zapisujemy postać w bazie
            _context.Add(postac);
            await _context.SaveChangesAsync(); // Musimy zapisać, żeby postać dostała nowe Id!

            // 3. MAGIA UX: Jeśli przyszliśmy z profilu gry/anime, od razu robimy relację!
            if (zasobId.HasValue && !string.IsNullOrEmpty(rola))
            {
                var relacja = new PostacZasobu // (Zostaw swoją nazwę modelu relacji)
                {
                    ZasobCyfrowyId = zasobId.Value,
                    PostacId = postac.Id,
                    Rola = rola
                };
                _context.PostacieZasobow.Add(relacja);
                await _context.SaveChangesAsync();

                // Dajemy znać, że się udało i zachęcamy do dalszej pracy
                TempData["SuccessMessage"] = "Postać została dodana i czeka na weryfikację. Możesz teraz kontynuować edycję gry lub dodać kolejną postać!";

                // ZMIANA TUTAJ: Wracamy do akcji "Edit", a nie "Details"!
                return RedirectToAction("Edit", "ZasobCyfrowy", new { id = zasobId.Value });
            }

            TempData["SuccessMessage"] = "Postać została zgłoszona i oczekuje na weryfikację przez administratora.";
            return RedirectToAction(nameof(Details), new { id = postac.Id });
        }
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

        var postac = await _context.Postacie.FindAsync(id);
        if (postac == null)
        {
            return NotFound();
        }
        return View(postac);
    }

    // POST: POSTACS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize] // Zwykły user może wejść
    public async Task<IActionResult> Edit(int? id, [Bind("Id,ImieINazwisko,Opis,SciezkaZdjecia")] Postac postac)
    {
        if (id != postac.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                // --- ZABEZPIECZENIE PRZED TROLLAMI ---
                // Jeśli edytuje to ktokolwiek inny niż Admin, cofamy postać do weryfikacji
                if (!User.IsInRole("Admin"))
                {
                    postac.Status = Inzynierka.Models.StatusZasobu.Oczekujacy;
                    TempData["SuccessMessage"] = "Zmiany zostały zapisane, ale postać musi zostać ponownie zweryfikowana przez moderatora.";
                }
                else
                {
                    // Jeśli admin sam to edytuje, to od razu jest zatwierdzone
                    postac.Status = Inzynierka.Models.StatusZasobu.Zatwierdzony;
                }

                _context.Update(postac);
                await _context.SaveChangesAsync();
            }
            // ... reszta catch(DbUpdateConcurrencyException) zostaje bez zmian ...
            catch (DbUpdateConcurrencyException)
            {
                if (!PostacExists(postac.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(postac);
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

    private bool PostacExists(int? id)
    {
        return _context.Postacie.Any(e => e.Id == id);
    }
}
