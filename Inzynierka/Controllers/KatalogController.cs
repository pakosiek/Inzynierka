using Inzynierka.Data;
using Inzynierka.ViewModels;
using Inzynierka.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Inzynierka.Controllers
{
    public class KatalogController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KatalogController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Katalog/Top?kategoria=GRA
        public async Task<IActionResult> Top(string kategoria)
        {
            if (string.IsNullOrEmpty(kategoria)) return RedirectToAction("Index", "Home");

            ViewBag.Kategoria = kategoria.ToUpper();

            // 1. Złożone zapytanie LINQ wykonujące kalkulacje po stronie bazy danych
            var topZasoby = await _context.ZasobyCyfrowe
                .Include(z => z.Kategoria)
                .Where(z => z.Kategoria.Nazwa.ToUpper() == kategoria.ToUpper())
                .Select(z => new ZasobRankingViewModel
                {
                    Zasob = z,
                    // Liczymy średnią tylko z ocen > 0 (by pominąć puste wpisy np. "Planowane")
                    SredniaOcena = _context.Oceny
                        .Where(o => o.ZasobCyfrowyId == z.Id && o.Wartosc > 0)
                        .Average(o => (double?)o.Wartosc) ?? 0.0,
                    LiczbaGlosow = _context.Oceny
                        .Count(o => o.ZasobCyfrowyId == z.Id && o.Wartosc > 0)
                })
                .Where(z => z.LiczbaGlosow > 0) // Odrzucamy te bez głosów
                .OrderByDescending(z => z.SredniaOcena) // Sortujemy od najwyższej oceny
                .ThenByDescending(z => z.LiczbaGlosow) // W przypadku remisu wygrywa ta z większą ilością głosów
                .Take(50) // Pobieramy top 50
                .ToListAsync();

            // 2. Jeśli użytkownik jest zalogowany, wyciągamy jego oceny do słownika,
            // aby szybko wyświetlić kolumnę "Twoja ocena" w tabeli (jak na MAL-u).
            if (User.Identity.IsAuthenticated)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var mojeOceny = await _context.Oceny
                    .Where(o => o.UzytkownikId == userId)
                    .ToDictionaryAsync(o => o.ZasobCyfrowyId, o => o);

                ViewBag.MojeOceny = mojeOceny;
            }

            return View(topZasoby);
        }
        // GET: Katalog/Szukaj
        public async Task<IActionResult> Szukaj(string kategoria, string szukanaFraza, List<int> wybraneGatunki, string wybranaCechaNazwa, string wybranaCechaWartosc)
        {
            if (string.IsNullOrEmpty(kategoria)) return RedirectToAction("Index", "Home");

            var kat = await _context.Kategorie.FirstOrDefaultAsync(k => k.Nazwa.ToUpper() == kategoria.ToUpper());
            if (kat == null) return NotFound();

            bool czyWyszukiwano = !string.IsNullOrWhiteSpace(szukanaFraza) ||
                                  (wybraneGatunki != null && wybraneGatunki.Any()) ||
                                  (!string.IsNullOrWhiteSpace(wybranaCechaNazwa) && !string.IsNullOrWhiteSpace(wybranaCechaWartosc));

            // 1. Ustalenie nazwy cechy dla twórców w zależności od kategorii (nad tworzeniem viewModel)
            string nazwaCechyTworcow = kategoria.ToUpper() switch
            {
                "GRA" => "Deweloper",
                "ANIME" => "Studio",
                "FILM" => "Reżyser",
                _ => "Twórca"
            };

            var viewModel = new WyszukiwarkaViewModel
            {
                Kategoria = kategoria.ToUpper(),
                SzukanaFraza = szukanaFraza,
                WybraneGatunki = wybraneGatunki ?? new List<int>(),
                WybranaCechaNazwa = wybranaCechaNazwa,
                WybranaCechaWartosc = wybranaCechaWartosc,
                NazwaCechyTworcow = nazwaCechyTworcow, // <-- UPEWNIJ SIĘ, ŻE TA LINIJKA TU JEST
                DostepneGatunki = await _context.Gatunki.Where(g => g.KategoriaId == kat.KategoriaId).OrderBy(g => g.Nazwa).ToListAsync(),
                CzyWyszukiwano = czyWyszukiwano
            };

            // 1. BUDOWANIE STRONY GŁÓWNEJ
            if (!czyWyszukiwano)
            {
                var cechyDlaKategorii = await _context.CechyKategorii
                    .Where(c => c.KategoriaId == kat.KategoriaId)
                    .ToListAsync();

                foreach (var cecha in cechyDlaKategorii)
                {
                    // KROK 1: Pobieramy wszystkie surowe ciągi znaków z bazy do pamięci RAM, 
                    // ponieważ SQL nie potrafi domyślnie używać metody .Split(',')
                    var suroweWartosci = await _context.CechyZasobow
                        .Where(cz => cz.CechaKategoriiId == cecha.Id && !string.IsNullOrWhiteSpace(cz.Wartosc))
                        .Select(cz => cz.Wartosc)
                        .ToListAsync();

                    // KROK 2: Rozbijamy po przecinku, czyścimy ze spacji, grupujemy i sortujemy w C#
                    var najczestszeWartosci = suroweWartosci
                        .SelectMany(w => w.Split(',', StringSplitOptions.RemoveEmptyEntries))
                        .Select(w => w.Trim()) // Usuwa spacje przed i po (np. " Sega" -> "Sega")
                        .GroupBy(w => w)
                        .OrderByDescending(g => g.Count())
                        .Select(g => g.Key)
                        .Take(20)
                        .ToList();

                    if (najczestszeWartosci.Any())
                    {
                        viewModel.DostepneCechy.Add(cecha.Nazwa, najczestszeWartosci);
                    }
                }
            }
            // 2. WYSZUKIWANIE WYNIKÓW
            else
            {
                var query = _context.ZasobyCyfrowe
                    .Include(z => z.GatunkiZasobu)
                        .ThenInclude(gz => gz.Gatunek)
                    .Include(z => z.CechyZasobu)
                        .ThenInclude(cz => cz.CechaKategorii)
                    .Include(z => z.Oceny)
                    .Where(z => z.KategoriaId == kat.KategoriaId && z.Status == StatusZasobu.Zatwierdzony)
                    .AsQueryable();

                // ZAKTUALIZOWANY BLOK WYSZUKIWANIA PO FRAZIE
                if (!string.IsNullOrWhiteSpace(szukanaFraza))
                {
                    query = query.Where(z =>
                        z.Tytul.Contains(szukanaFraza) ||
                        (z.TytulyAlternatywne != null && z.TytulyAlternatywne.Contains(szukanaFraza)));
                }

                if (wybraneGatunki != null && wybraneGatunki.Any())
                {
                    query = query.Where(z => z.GatunkiZasobu.Any(gz => wybraneGatunki.Contains(gz.GatunekId)));
                }

                if (!string.IsNullOrWhiteSpace(wybranaCechaNazwa) && !string.IsNullOrWhiteSpace(wybranaCechaWartosc))
                {
                    query = query.Where(z => z.CechyZasobu.Any(cz =>
                        cz.CechaKategorii.Nazwa == wybranaCechaNazwa &&
                        cz.Wartosc.Contains(wybranaCechaWartosc)));
                }


                // NOWOŚĆ: Najpierw pobieramy max 100 wyników, a potem wyliczamy dla nich średnią
                var pobraneZasoby = await query
                    .OrderBy(z => z.Tytul)
                    .Take(100)
                    .ToListAsync();

                viewModel.Wyniki = pobraneZasoby.Select(z => new ZasobRankingViewModel
                {
                    Zasob = z,
                    SredniaOcena = z.Oceny.Where(o => o.Wartosc > 0).Average(o => (double?)o.Wartosc) ?? 0.0,
                    LiczbaGlosow = z.Oceny.Count(o => o.Wartosc > 0)
                }).ToList();
            }

            return View(viewModel);
        }
    }
}