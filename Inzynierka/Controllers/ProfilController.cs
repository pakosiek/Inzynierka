using Inzynierka.Data; // Dodane, aby mieć dostęp do ApplicationDbContext
using Inzynierka.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // Dodane dla Include() i ToListAsync()

namespace Inzynierka.Controllers
{
    [Authorize]
    public class ProfilController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _env;
        private readonly ApplicationDbContext _context; // Dodajemy kontekst bazy danych

        // Rozszerzamy konstruktor o ApplicationDbContext
        public ProfilController(UserManager<ApplicationUser> userManager, IWebHostEnvironment env, ApplicationDbContext context)
        {
            _userManager = userManager;
            _env = env;
            _context = context;
        }

        // Akcja wyświetlająca profil (GET)
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            ViewBag.IsAdmin = await _userManager.IsInRoleAsync(user, "Admin");

            // --- NOWOŚĆ: Wyciągamy z bazy wszystkie oceny tego użytkownika ---
            // Dociągamy do nich powiązany Zasób Cyfrowy oraz jego Kategorię,
            // a na koniec sortujemy je od najnowszych.
            var mojeOceny = await _context.Oceny
                .Include(o => o.ZasobCyfrowy)
                    .ThenInclude(z => z.Kategoria)
                .Where(o => o.UzytkownikId == user.Id)
                .OrderByDescending(o => o.DataWystawienia)
                .ToListAsync();

            // Przekazujemy listę do widoku
            ViewBag.MojeOceny = mojeOceny;

            return View(user);
        }

        // GET: Profil/Lista?kategoria=GRA
        // GET: Profil/Lista?kategoria=GRA&sortOrder=score_desc
        public async Task<IActionResult> Lista(string kategoria, string sortOrder)
        {
            if (string.IsNullOrEmpty(kategoria)) return RedirectToAction(nameof(Index));

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            // 1. Dynamiczne nazewnictwo dla ostatniej aktywności
            string ostatnioTekst = kategoria.ToUpper() switch
            {
                "GRA" => "Ostatnio grane",
                "ANIME" or "FILM" or "SERIAL" => "Ostatnio oglądane",
                "MANGA" => "Ostatnio czytane",
                _ => "Ostatnio aktualizowane"
            };

            ViewBag.OstatnioTekst = ostatnioTekst;
            ViewBag.Kategoria = kategoria.ToUpper();
            ViewBag.CurrentSort = sortOrder; // Przekazujemy do widoku, żeby wiedział, co zaznaczyć na liście

            // 2. Podstawowe zapytanie (IQueryable) - jeszcze nie pobiera danych z bazy!
            var ocenyQuery = _context.Oceny
                .Include(o => o.ZasobCyfrowy)
                    .ThenInclude(z => z.Kategoria)
                .Where(o => o.UzytkownikId == user.Id && o.ZasobCyfrowy.Kategoria.Nazwa.ToUpper() == kategoria.ToUpper());

            // 3. Aplikowanie sortowania (Entity Framework przetłumaczy to na optymalnego SQL-a)
            ocenyQuery = sortOrder switch
            {
                "score_desc" => ocenyQuery.OrderByDescending(o => o.Wartosc),
                "score_asc" => ocenyQuery.OrderBy(o => o.Wartosc),
                "title_asc" => ocenyQuery.OrderBy(o => o.ZasobCyfrowy.Tytul),
                "title_desc" => ocenyQuery.OrderByDescending(o => o.ZasobCyfrowy.Tytul),
                // Globalny ranking: wyliczamy średnią ocen danego zasobu wśród wszystkich użytkowników
                "global_rating" => ocenyQuery.OrderByDescending(o => _context.Oceny
                                        .Where(all => all.ZasobCyfrowyId == o.ZasobCyfrowyId && all.Wartosc > 0)
                                        .Average(all => (double?)all.Wartosc) ?? 0),
                // Popularność: wyliczamy ilość wystąpień danego zasobu we wszystkich bibliotekach
                "popularity" => ocenyQuery.OrderByDescending(o => _context.Oceny
                                        .Count(all => all.ZasobCyfrowyId == o.ZasobCyfrowyId)),
                "date_asc" => ocenyQuery.OrderBy(o => o.DataWystawienia),
                _ => ocenyQuery.OrderByDescending(o => o.DataWystawienia) // Domyślnie ("date_desc")
            };

            // 4. Pobieramy już posortowane dane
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

                    // BEZPIECZNE POBIERANIE ŚCIEŻKI
                    // Jeśli _env.WebRootPath jest null, tworzymy ścieżkę awaryjną
                    string webRootPath = _env.WebRootPath;
                    if (string.IsNullOrWhiteSpace(webRootPath))
                    {
                        webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                    }

                    // 1. Tworzymy folder docelowy
                    var folderDocelowy = Path.Combine(webRootPath, "images", "awatary");
                    if (!Directory.Exists(folderDocelowy))
                    {
                        Directory.CreateDirectory(folderDocelowy);
                    }

                    // 2. Unikalna nazwa pliku
                    var nazwaPliku = Guid.NewGuid().ToString() + "_" + Path.GetFileName(awatar.FileName);
                    var pelnaSciezka = Path.Combine(folderDocelowy, nazwaPliku);

                    // 3. Fizyczny zapis pliku
                    using (var stream = new FileStream(pelnaSciezka, FileMode.Create))
                    {
                        await awatar.CopyToAsync(stream);
                    }

                    // 4. Sprzątanie starego awatara
                    if (!string.IsNullOrEmpty(user.SciezkaAwatara))
                    {
                        var staraSciezka = Path.Combine(webRootPath, user.SciezkaAwatara.TrimStart('/', '\\'));
                        if (System.IO.File.Exists(staraSciezka))
                        {
                            System.IO.File.Delete(staraSciezka);
                        }
                    }

                    // 5. Zapis w bazie danych
                    user.SciezkaAwatara = "/images/awatary/" + nazwaPliku;
                    await _userManager.UpdateAsync(user);
                }
            }
            catch (Exception ex)
            {
                // Zamiast crashować całą aplikację, w przypadku błędu system wypisze go w konsoli Visual Studio
                Console.WriteLine("BŁĄD ZAPISU AWATARA: " + ex.Message);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}