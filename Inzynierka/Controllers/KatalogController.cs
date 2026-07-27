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
                    .GroupBy(o => o.ZasobCyfrowyId) // 1. Grupujemy wszystkie oceny po ID gry
    .ToDictionaryAsync(g => g.Key, g => g.FirstOrDefault()); // 2. Z każdej grupy bierzemy tylko pierwszą ocenę

                ViewBag.MojeOceny = mojeOceny;
            }

            return View(topZasoby);
        }
        // Zmieniliśmy int? rok na string? rok
        public async Task<IActionResult> Sezonowe(string kategoria, string? sezon, string? rok)
        {
            if (string.IsNullOrEmpty(kategoria) || (string.IsNullOrEmpty(sezon) && string.IsNullOrEmpty(rok)))
                return RedirectToAction("Index", "Home");

            var kat = await _context.Kategorie.FirstOrDefaultAsync(k => k.Nazwa.ToUpper() == kategoria.ToUpper());
            if (kat == null) return NotFound();

            List<string> dostepneZakladki;
            string aktualnyOkres;
            string nazwaWyszukiwanejCechy;
            string wartoscWyszukiwana;

            if (kat.Nazwa.ToUpper() == "ANIME")
            {
                dostepneZakladki = new List<string> { "Wiosna 2026", "Lato 2026", "Jesień 2026", "Zima 2027", "Później" };
                aktualnyOkres = sezon;
                nazwaWyszukiwanejCechy = "Sezon";
                wartoscWyszukiwana = sezon;
            }
            else
            {
                string aktualnyRokStr = string.IsNullOrEmpty(rok) ? DateTime.Now.Year.ToString() : rok;

                if (aktualnyRokStr == "Później")
                {
                    // Jeśli wybrano "Później", budujemy okno dla obecnego roku i dodajemy zakładkę Później
                    dostepneZakladki = new List<string> { DateTime.Now.Year.ToString(), (DateTime.Now.Year + 1).ToString(), (DateTime.Now.Year + 2).ToString(), "Później" };
                    aktualnyOkres = "Później";
                    nazwaWyszukiwanejCechy = "Data premiery";
                    wartoscWyszukiwana = "TBA"; // Szukamy gier oznaczonych w bazie jako TBA
                }
                else
                {
                    // Tradycyjne przesuwanie okna
                    int wybranyRok;
                    if (!int.TryParse(aktualnyRokStr, out wybranyRok)) wybranyRok = DateTime.Now.Year;

                    dostepneZakladki = new List<string> { (wybranyRok - 1).ToString(), wybranyRok.ToString(), (wybranyRok + 1).ToString(), "Później" };
                    aktualnyOkres = wybranyRok.ToString();
                    nazwaWyszukiwanejCechy = "Data premiery";
                    wartoscWyszukiwana = wybranyRok.ToString();
                }
            }

            string nazwaCechyTworcow = kategoria.ToUpper() switch
            {
                "GRA" => "Deweloper",
                "ANIME" => "Studio",
                "FILM" => "Reżyser",
                _ => "Twórca"
            };

            var query = _context.ZasobyCyfrowe
                .Include(z => z.GatunkiZasobu).ThenInclude(gz => gz.Gatunek)
                .Include(z => z.CechyZasobu).ThenInclude(cz => cz.CechaKategorii)
                .Include(z => z.Oceny)
                .Where(z => z.KategoriaId == kat.KategoriaId && z.Status == Inzynierka.Models.StatusZasobu.Zatwierdzony)
                .Where(z => z.CechyZasobu.Any(cz => cz.CechaKategorii.Nazwa == nazwaWyszukiwanejCechy && cz.Wartosc.Contains(wartoscWyszukiwana)))
                .OrderByDescending(z => z.Oceny.Count(o => o.Wartosc > 0));

            var pobraneZasoby = await query.ToListAsync();

            var viewModel = new SezonoweViewModel
            {
                Kategoria = kategoria.ToUpper(),
                AktualnySezon = aktualnyOkres,
                NawigacjaSezonow = dostepneZakladki,
                NazwaCechyTworcow = nazwaCechyTworcow,
                Wyniki = pobraneZasoby.Select(z => new ZasobRankingViewModel
                {
                    Zasob = z,
                    SredniaOcena = z.Oceny.Where(o => o.Wartosc > 0).Average(o => (double?)o.Wartosc) ?? 0.0,
                    LiczbaGlosow = z.Oceny.Count(o => o.Wartosc > 0)
                }).ToList()
            };

            return View(viewModel);
        }
        // GET: Katalog/Szukaj
        public async Task<IActionResult> Szukaj(string kategoria, string szukanaFraza, List<int> wybraneGatunki, string wybranaCechaNazwa, string wybranaCechaWartosc, string sortowanie)
        {
            if (string.IsNullOrEmpty(kategoria)) return RedirectToAction("Index", "Home");

            var kat = await _context.Kategorie.FirstOrDefaultAsync(k => k.Nazwa.ToUpper() == kategoria.ToUpper());
            if (kat == null) return NotFound();

            bool czyWyszukiwano = !string.IsNullOrWhiteSpace(szukanaFraza) ||
                          (wybraneGatunki != null && wybraneGatunki.Any()) ||
                          (!string.IsNullOrWhiteSpace(wybranaCechaNazwa) && !string.IsNullOrWhiteSpace(wybranaCechaWartosc)) ||
                          !string.IsNullOrWhiteSpace(sortowanie); // <-- Ten warunek załatwia sprawę

            // Zapisujemy wybrany filtr do ViewBag, żeby widok wiedział, co zaznaczyć w dropdownie po przeładowaniu
            ViewBag.AktualneSortowanie = sortowanie;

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

                // NOWOŚĆ: Logika sortowania przed dociągnięciem wyników z bazy
                switch (sortowanie)
                {
                    case "srednia":
                        // Zabezpieczamy się na wypadek dzielenia przez zero, dając ocenę 0 dla braku głosów
                        query = query.OrderByDescending(z =>
                            z.Oceny.Where(o => o.Wartosc > 0).Any()
                            ? z.Oceny.Where(o => o.Wartosc > 0).Average(o => (double?)o.Wartosc)
                            : 0);
                        break;
                    case "popularnosc":
                        query = query.OrderByDescending(z => z.Oceny.Count(o => o.Wartosc > 0));
                        break;
                    case "data_premiery":
                        query = query.OrderByDescending(z => z.Id);
                        break;
                    default:
                        // Domyślne sortowanie alfabetyczne
                        query = query.OrderBy(z => z.Tytul);
                        break;
                }

                // Teraz pobieramy max 100 (odpowiednio już posortowanych) wyników
                var pobraneZasoby = await query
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