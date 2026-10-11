using Inzynierka.Data;
using Inzynierka.Models;
using Inzynierka.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Inzynierka.Controllers
{
    // Przygotowuje rankingi, zestawienia sezonowe oraz wyniki wyszukiwania zasobów.
    public class KatalogController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KatalogController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Wyświetla najwyżej oceniane zasoby z wybranej kategorii.
        public async Task<IActionResult> Top(string kategoria)
        {
            if (string.IsNullOrEmpty(kategoria))
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Kategoria = kategoria.ToUpper();

            var topZasoby = await _context.ZasobyCyfrowe
                .Include(z => z.Kategoria)
                .Where(z => z.Kategoria.Nazwa.ToUpper() == kategoria.ToUpper())
                .Select(z => new ZasobRankingViewModel
                {
                    Zasob = z,
                    SredniaOcena = _context.Oceny
                        .Where(o => o.ZasobCyfrowyId == z.Id && o.Wartosc > 0)
                        .Average(o => (double?)o.Wartosc) ?? 0.0,
                    LiczbaGlosow = _context.Oceny
                        .Count(o => o.ZasobCyfrowyId == z.Id && o.Wartosc > 0)
                })
                // Zasoby bez ocen nie trafiają do rankingu; przy remisie decyduje liczba głosów.
                .Where(z => z.LiczbaGlosow > 0)
                .OrderByDescending(z => z.SredniaOcena)
                .ThenByDescending(z => z.LiczbaGlosow)
                .Take(50)
                .ToListAsync();

            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                // Oceny użytkownika są przekazywane widokowi w jednym słowniku dla całej listy.
                var mojeOceny = await _context.Oceny
                    .Where(o => o.UzytkownikId == userId)
                    .GroupBy(o => o.ZasobCyfrowyId)
                    .ToDictionaryAsync(g => g.Key, g => g.FirstOrDefault());

                ViewBag.MojeOceny = mojeOceny;
            }

            return View(topZasoby);
        }

        // Pokazuje zatwierdzone zasoby, których premiera przypada na wybrany sezon.
        public async Task<IActionResult> Sezonowe(
            string kategoria,
            string? sezon,
            string? rok,
            string? poraRoku)
        {
            if (string.IsNullOrWhiteSpace(kategoria))
            {
                return RedirectToAction("Index", "Home");
            }

            var kat = await _context.Kategorie
                .FirstOrDefaultAsync(k =>
                    k.Nazwa.ToUpper() == kategoria.ToUpper());

            if (kat == null)
            {
                return NotFound();
            }

            var dzisiaj = DateTime.Today;

            // Zima obejmuje grudzień poprzedniego roku oraz styczeń i luty wskazanego roku.
            var nazwaDomyslnegoSezonu = dzisiaj.Month switch
            {
                12 => "Zima",
                1 or 2 => "Zima",
                >= 3 and <= 5 => "Wiosna",
                >= 6 and <= 8 => "Lato",
                _ => "Jesień"
            };

            var rokDomyslnegoSezonu = dzisiaj.Month == 12
                ? dzisiaj.Year + 1
                : dzisiaj.Year;

            if (!string.IsNullOrWhiteSpace(poraRoku))
            {
                var dozwolonePoryRoku = new[] { "Zima", "Wiosna", "Lato", "Jesień" };
                if (!dozwolonePoryRoku.Contains(poraRoku) ||
                    !int.TryParse(rok, out var wybranyRok) ||
                    wybranyRok < 1950 || wybranyRok > dzisiaj.Year + 5)
                {
                    return BadRequest();
                }

                sezon = $"{poraRoku} {wybranyRok}";
            }

            var czyPozniej = string.Equals(
                sezon?.Trim(),
                "Później",
                StringComparison.OrdinalIgnoreCase);

            if (string.IsNullOrWhiteSpace(sezon) || czyPozniej)
            {
                // Parametr „rok” pozostaje obsługiwany dla odnośników utworzonych wcześniej.
                if (int.TryParse(rok, out var rokZeStaregoLinku))
                {
                    rokDomyslnegoSezonu = rokZeStaregoLinku;
                }

                if (!czyPozniej)
                {
                    sezon = $"{nazwaDomyslnegoSezonu} {rokDomyslnegoSezonu}";
                }
            }

            sezon = sezon!.Trim();
            var sezonDoNawigacji = czyPozniej
                ? $"{nazwaDomyslnegoSezonu} {rokDomyslnegoSezonu}"
                : sezon;

            var czesciSezonu = sezonDoNawigacji.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries);

            if (czesciSezonu.Length != 2 ||
                !int.TryParse(czesciSezonu[1], out var rokSezonu))
            {
                return BadRequest();
            }

            var nazwaSezonu = czesciSezonu[0];

            // Prefiksy miesięcy pozwalają filtrować daty zapisane jako RRRR-MM-DD.
            var miesiace = nazwaSezonu switch
            {
                "Zima" => new[]
                {
                    $"{rokSezonu - 1}-12",
                    $"{rokSezonu}-01",
                    $"{rokSezonu}-02"
                },
                "Wiosna" => new[]
                {
                    $"{rokSezonu}-03",
                    $"{rokSezonu}-04",
                    $"{rokSezonu}-05"
                },
                "Lato" => new[]
                {
                    $"{rokSezonu}-06",
                    $"{rokSezonu}-07",
                    $"{rokSezonu}-08"
                },
                "Jesień" => new[]
                {
                    $"{rokSezonu}-09",
                    $"{rokSezonu}-10",
                    $"{rokSezonu}-11"
                },
                _ => Array.Empty<string>()
            };

            if (miesiace.Length == 0)
            {
                return BadRequest();
            }

            // Nawigacja obejmuje cztery kolejne sezony, także gdy przechodzą na następny rok.
            var wszystkieSezony = Enumerable
                .Range(rokSezonu - 1, 3)
                .SelectMany(rok => new[] { "Zima", "Wiosna", "Lato", "Jesień" }
                    .Select(nazwa => $"{nazwa} {rok}"))
                .ToList();

            var indeksSezonu = wszystkieSezony.IndexOf(sezonDoNawigacji);

            if (indeksSezonu < 0)
            {
                return BadRequest();
            }

            var poczatekZakladek = Math.Clamp(
                indeksSezonu - 1,
                0,
                wszystkieSezony.Count - 4);

            var dostepneZakladki = wszystkieSezony
                .Skip(poczatekZakladek)
                .Take(4)
                .ToList();

            if (!kat.Nazwa.Equals("ANIME", StringComparison.OrdinalIgnoreCase))
            {
                dostepneZakladki.Add("Później");
            }

            var nazwaCechyTworcow = kat.Nazwa.ToUpper() switch
            {
                "GRA" => "Deweloper",
                "ANIME" => "Studio",
                "FILM" => "Reżyser",
                _ => "Twórca"
            };

            // Wczytane relacje są potrzebne widokowi do prezentacji gatunków, cech i ocen.
            var query = _context.ZasobyCyfrowe
                .Include(z => z.GatunkiZasobu)
                    .ThenInclude(gz => gz.Gatunek)
                .Include(z => z.CechyZasobu)
                    .ThenInclude(cz => cz.CechaKategorii)
                .Include(z => z.Oceny)
                .Where(z =>
                    z.KategoriaId == kat.KategoriaId &&
                    z.Status == StatusZasobu.Zatwierdzony);

            if (czyPozniej && kat.Nazwa.Equals("ANIME", StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest();
            }

            if (czyPozniej)
            {
                // „Później” zbiera pozycje bez ustalonego miesiąca: sam rok albo TBA.
                query = query.Where(z => z.CechyZasobu.Any(cz =>
                    cz.CechaKategorii.Nazwa == "Data premiery" &&
                    (cz.Wartosc == "TBA" || cz.Wartosc.Length == 4)));
            }
            else if (kat.Nazwa.Equals(
                "ANIME",
                StringComparison.OrdinalIgnoreCase))
            {
                // Wpisy anime mają sezon zapisany jako tekst, np. „Jesień 2026”.
                query = query.Where(z => z.CechyZasobu.Any(cz =>
                    cz.CechaKategorii.Nazwa == "Sezon" &&
                    cz.Wartosc.Contains(sezon)));
            }
            else
            {
                // Pozostałe kategorie są przypisywane do sezonu na podstawie miesiąca premiery.
                query = query.Where(z => z.CechyZasobu.Any(cz =>
                    cz.CechaKategorii.Nazwa == "Data premiery" &&
                    (
                        cz.Wartosc.StartsWith(miesiace[0]) ||
                        cz.Wartosc.StartsWith(miesiace[1]) ||
                        cz.Wartosc.StartsWith(miesiace[2])
                    )));
            }

            // Popularniejsze pozycje są wyświetlane wcześniej.
            var pobraneZasoby = await query
                .OrderByDescending(z =>
                    z.Oceny.Count(o => o.Wartosc > 0))
                .ToListAsync();

            var viewModel = new SezonoweViewModel
            {
                Kategoria = kat.Nazwa.ToUpper(),
                AktualnySezon = czyPozniej ? "Później" : sezon,
                NawigacjaSezonow = dostepneZakladki,
                NazwaCechyTworcow = nazwaCechyTworcow,
                Wyniki = pobraneZasoby.Select(z => new ZasobRankingViewModel
                {
                    Zasob = z,
                    SredniaOcena = z.Oceny
                        .Where(o => o.Wartosc > 0)
                        .Average(o => (double?)o.Wartosc) ?? 0.0,
                    LiczbaGlosow = z.Oceny.Count(o => o.Wartosc > 0)
                }).ToList()
            };

            return View(viewModel);
        }

        // Przygotowuje filtry albo zwraca wyniki wyszukiwania w wybranej kategorii.
        public async Task<IActionResult> Szukaj(
            string kategoria,
            string szukanaFraza,
            List<int> wybraneGatunki,
            string wybranaCechaNazwa,
            string wybranaCechaWartosc,
            string sortowanie)
        {
            if (string.IsNullOrEmpty(kategoria))
            {
                return RedirectToAction("Index", "Home");
            }

            var kat = await _context.Kategorie
                .FirstOrDefaultAsync(k =>
                    k.Nazwa.ToUpper() == kategoria.ToUpper());

            if (kat == null)
            {
                return NotFound();
            }

            var czyWyszukiwano =
                !string.IsNullOrWhiteSpace(szukanaFraza) ||
                (wybraneGatunki != null && wybraneGatunki.Any()) ||
                (!string.IsNullOrWhiteSpace(wybranaCechaNazwa) &&
                 !string.IsNullOrWhiteSpace(wybranaCechaWartosc)) ||
                !string.IsNullOrWhiteSpace(sortowanie);

            ViewBag.AktualneSortowanie = sortowanie;

            var nazwaCechyTworcow = kategoria.ToUpper() switch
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
                NazwaCechyTworcow = nazwaCechyTworcow,
                DostepneGatunki = await _context.Gatunki
                    .Where(g => g.KategoriaId == kat.KategoriaId)
                    .OrderBy(g => g.Nazwa)
                    .ToListAsync(),
                CzyWyszukiwano = czyWyszukiwano
            };

            if (!czyWyszukiwano)
            {
                // Bez aktywnych filtrów widok podpowiada najczęściej używane wartości cech.
                var cechyDlaKategorii = await _context.CechyKategorii
                    .Where(c => c.KategoriaId == kat.KategoriaId)
                    .ToListAsync();

                foreach (var cecha in cechyDlaKategorii)
                {
                    var suroweWartosci = await _context.CechyZasobow
                        .Where(cz =>
                            cz.CechaKategoriiId == cecha.Id &&
                            !string.IsNullOrWhiteSpace(cz.Wartosc))
                        .Select(cz => cz.Wartosc)
                        .ToListAsync();

                    var najczestszeWartosci = suroweWartosci
                        .SelectMany(w =>
                            w.Split(',', StringSplitOptions.RemoveEmptyEntries))
                        .Select(w => w.Trim())
                        .GroupBy(w => w)
                        .OrderByDescending(g => g.Count())
                        .Select(g => g.Key)
                        .Take(20)
                        .ToList();

                    if (najczestszeWartosci.Any())
                    {
                        viewModel.DostepneCechy.Add(
                            cecha.Nazwa,
                            najczestszeWartosci);
                    }
                }
            }
            else
            {
                // Każdy podany filtr zawęża listę zatwierdzonych zasobów.
                var query = _context.ZasobyCyfrowe
                    .Include(z => z.GatunkiZasobu)
                        .ThenInclude(gz => gz.Gatunek)
                    .Include(z => z.CechyZasobu)
                        .ThenInclude(cz => cz.CechaKategorii)
                    .Include(z => z.Oceny)
                    .Where(z =>
                        z.KategoriaId == kat.KategoriaId &&
                        z.Status == StatusZasobu.Zatwierdzony)
                    .AsQueryable();

                if (!string.IsNullOrWhiteSpace(szukanaFraza))
                {
                    query = query.Where(z =>
                        z.Tytul.Contains(szukanaFraza) ||
                        (z.TytulyAlternatywne != null &&
                         z.TytulyAlternatywne.Contains(szukanaFraza)));
                }

                if (wybraneGatunki != null && wybraneGatunki.Any())
                {
                    query = query.Where(z =>
                        z.GatunkiZasobu.Any(gz =>
                            wybraneGatunki.Contains(gz.GatunekId)));
                }

                if (!string.IsNullOrWhiteSpace(wybranaCechaNazwa) &&
                    !string.IsNullOrWhiteSpace(wybranaCechaWartosc))
                {
                    query = query.Where(z =>
                        z.CechyZasobu.Any(cz =>
                            cz.CechaKategorii.Nazwa == wybranaCechaNazwa &&
                            cz.Wartosc.Contains(wybranaCechaWartosc)));
                }

                switch (sortowanie)
                {
                    case "srednia":
                        query = query.OrderByDescending(z =>
                            z.Oceny.Where(o => o.Wartosc > 0).Any()
                                ? z.Oceny
                                    .Where(o => o.Wartosc > 0)
                                    .Average(o => (double?)o.Wartosc)
                                : 0);
                        break;

                    case "popularnosc":
                        query = query.OrderByDescending(z =>
                            z.Oceny.Count(o => o.Wartosc > 0));
                        break;

                    case "data_premiery":
                        query = query.OrderByDescending(z => z.Id);
                        break;

                    default:
                        query = query.OrderBy(z => z.Tytul);
                        break;
                }

                var pobraneZasoby = await query
                    .Take(100)
                    .ToListAsync();

                viewModel.Wyniki = pobraneZasoby
                    .Select(z => new ZasobRankingViewModel
                    {
                        Zasob = z,
                        SredniaOcena = z.Oceny
                            .Where(o => o.Wartosc > 0)
                            .Average(o => (double?)o.Wartosc) ?? 0.0,
                        LiczbaGlosow = z.Oceny.Count(o => o.Wartosc > 0)
                    })
                    .ToList();
            }

            return View(viewModel);
        }
    }
}
