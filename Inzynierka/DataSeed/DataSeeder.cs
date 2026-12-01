using System.Security;
using System.Text;
using Inzynierka.Data;
using Inzynierka.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Inzynierka.DataSeed
{
    // Uzupełnia brakujące kategorie, gatunki i cechy skonfigurowane poniżej.
    public static class DataSeeder
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var legacyCategories = await context.Kategorie
                .Where(k => k.Nazwa == "ANIME" || k.Nazwa == "MANGA")
                .ToListAsync();
            var legacyCategoryIds = legacyCategories.Select(k => k.KategoriaId).ToArray();

            if (legacyCategoryIds.Length > 0 &&
                !await context.ZasobyCyfrowe.AnyAsync(z => legacyCategoryIds.Contains(z.KategoriaId)))
            {
                var genreIds = await context.Gatunki
                    .Where(g => legacyCategoryIds.Contains(g.KategoriaId))
                    .Select(g => g.Id)
                    .ToArrayAsync();
                var attributeIds = await context.CechyKategorii
                    .Where(c => legacyCategoryIds.Contains(c.KategoriaId))
                    .Select(c => c.Id)
                    .ToArrayAsync();

                var haveAssignments = await context.GatunkiZasobow
                    .AnyAsync(g => genreIds.Contains(g.GatunekId)) ||
                    await context.CechyZasobow
                        .AnyAsync(c => attributeIds.Contains(c.CechaKategoriiId));

                if (!haveAssignments)
                {
                    context.CechyKategorii.RemoveRange(
                        context.CechyKategorii.Where(c => attributeIds.Contains(c.Id)));
                    context.Gatunki.RemoveRange(
                        context.Gatunki.Where(g => genreIds.Contains(g.Id)));
                    context.Kategorie.RemoveRange(legacyCategories);
                    await context.SaveChangesAsync();
                }
            }

            string[] nazwyKategorii = { "GRA", "FILM", "SERIAL", "KSIAZKA", "MUZYKA" };
            (string Kategoria, string Nazwa)[] gatunki =
            {
                ("GRA", "Action RPG"),
                ("GRA", "Action-Adventure"),
                ("GRA", "Bijatyka"),
                ("GRA", "Hack and slash"),
                ("GRA", "Horror"),
                ("GRA", "Indie"),
                ("GRA", "JRPG"),
                ("GRA", "MMORPG"),
                ("GRA", "Platformówka 3D"),
                ("GRA", "Przygodowa"),
                ("GRA", "Roguelike"),
                ("GRA", "RPG"),
                ("GRA", "Sandbox"),
                ("GRA", "Strategia czasu rzeczywistego (RTS)"),
                ("GRA", "Strategia turowa (TBS)"),
                ("GRA", "Strzelanka (FPS)"),
                ("GRA", "Strzelanka (TPS)"),
                ("GRA", "Survival"),
                ("GRA", "Symulacja"),
                ("GRA", "Wyścigi zręcznościowe"),
                ("FILM", "Akcja"),
                ("FILM", "Animacja"),
                ("FILM", "Biograficzny"),
                ("FILM", "Dramat"),
                ("FILM", "Familijny"),
                ("FILM", "Fantasy"),
                ("FILM", "Historyczny"),
                ("FILM", "Horror"),
                ("FILM", "Komedia"),
                ("FILM", "Kryminał"),
                ("FILM", "Melodramat"),
                ("FILM", "Musical"),
                ("FILM", "Przygodowy"),
                ("FILM", "Romans"),
                ("FILM", "Sci-Fi"),
                ("FILM", "Thriller"),
                ("FILM", "Wojenny"),
                ("FILM", "Western"),

                ("SERIAL", "Akcja"),
                ("SERIAL", "Animacja"),
                ("SERIAL", "Dokumentalny"),
                ("SERIAL", "Dramat"),
                ("SERIAL", "Fantasy"),
                ("SERIAL", "Historyczny"),
                ("SERIAL", "Horror"),
                ("SERIAL", "Komedia"),
                ("SERIAL", "Kryminał"),
                ("SERIAL", "Przygodowy"),
                ("SERIAL", "Reality show"),
                ("SERIAL", "Romans"),
                ("SERIAL", "Sci-Fi"),
                ("SERIAL", "Thriller"),

                ("KSIAZKA", "Biografia"),
                ("KSIAZKA", "Dramat"),
                ("KSIAZKA", "Esej"),
                ("KSIAZKA", "Fantasy"),
                ("KSIAZKA", "Historyczna"),
                ("KSIAZKA", "Horror"),
                ("KSIAZKA", "Kryminał"),
                ("KSIAZKA", "Literatura dziecięca"),
                ("KSIAZKA", "Literatura piękna"),
                ("KSIAZKA", "Literatura młodzieżowa"),
                ("KSIAZKA", "Naukowa"),
                ("KSIAZKA", "Obyczajowa"),
                ("KSIAZKA", "Poezja"),
                ("KSIAZKA", "Przygodowa"),
                ("KSIAZKA", "Reportaż"),
                ("KSIAZKA", "Romans"),
                ("KSIAZKA", "Sci-Fi"),
                ("KSIAZKA", "Thriller"),

                ("MUZYKA", "Pop"),
                ("MUZYKA", "Rock"),
                ("MUZYKA", "Hip-hop"),
                ("MUZYKA", "R&B"),
                ("MUZYKA", "Elektroniczna"),
                ("MUZYKA", "Jazz"),
                ("MUZYKA", "Klasyczna"),
                ("MUZYKA", "Metal"),
                ("MUZYKA", "Country"),
                ("MUZYKA", "Soundtrack"),
                ("MUZYKA", "Disco"),
                ("MUZYKA", "Folk"),
                ("MUZYKA", "Indie"),
                ("MUZYKA", "Punk"),
                ("MUZYKA", "Soul")
            };
            (string Kategoria, string Nazwa, string? DozwoloneWartosci)[] cechy =
            {
                ("GRA", "Data premiery", null),
                ("GRA", "Deweloper", null),
                ("GRA", "Platforma", null),
                ("GRA", "Tryb gry", null),
                ("GRA", "Klasyfikacja wiekowa", null),
                ("GRA", "Polska wersja językowa", null),
                ("GRA", "Model biznesowy", null),
                ("FILM", "Data premiery", null),
                ("FILM", "Reżyser", null),
                ("FILM", "Scenariusz", null),
                ("FILM", "Czas trwania", null),
                ("FILM", "Kraj produkcji", null),
                ("FILM", "Język", null),
                ("FILM", "Produkcja", null),
                ("SERIAL", "Data premiery", null),
                ("SERIAL", "Twórca", null),
                ("SERIAL", "Liczba sezonów", null),
                ("SERIAL", "Liczba odcinków", null),
                ("SERIAL", "Status emisji", null),
                ("SERIAL", "Platforma", null),
                ("SERIAL", "Kraj produkcji", null),
                ("SERIAL", "Język", null),
                ("KSIAZKA", "Data premiery", null),
                ("KSIAZKA", "Autor", null),
                ("KSIAZKA", "Wydawnictwo", null),
                ("KSIAZKA", "Liczba stron", null),
                ("KSIAZKA", "ISBN", null),
                ("KSIAZKA", "Język", null),
                ("KSIAZKA", "Seria", null),
                ("MUZYKA", "Data premiery", null),
                ("MUZYKA", "Wykonawca", null),
                ("MUZYKA", "Album", null),
                ("MUZYKA", "Wytwórnia", null),
                ("MUZYKA", "Czas trwania", null),
                ("MUZYKA", "Język", null),
                ("MUZYKA", "Format", null)
            };

            var istniejaceKategorie = await context.Kategorie.ToListAsync();
            var nazwyIstniejacychKategorii = new HashSet<string>(
                istniejaceKategorie.Select(k => k.Nazwa),
                StringComparer.OrdinalIgnoreCase);

            foreach (var nazwa in nazwyKategorii)
            {
                if (!string.IsNullOrWhiteSpace(nazwa) && nazwyIstniejacychKategorii.Add(nazwa.Trim()))
                    context.Kategorie.Add(new Kategoria { Nazwa = nazwa.Trim() });
            }

            await context.SaveChangesAsync();

            var identyfikatoryKategorii = await context.Kategorie
                .ToDictionaryAsync(k => k.Nazwa, k => k.KategoriaId, StringComparer.OrdinalIgnoreCase);

            var istniejaceGatunki = await context.Gatunki
                .Select(g => new { g.KategoriaId, g.Nazwa })
                .ToListAsync();
            var kluczeIstniejacychGatunkow = new HashSet<string>(
                istniejaceGatunki.Select(g => $"{g.KategoriaId}\u001f{g.Nazwa}"),
                StringComparer.OrdinalIgnoreCase);

            foreach (var gatunek in gatunki)
            {
                if (identyfikatoryKategorii.TryGetValue(gatunek.Kategoria, out var kategoriaId) &&
                    kluczeIstniejacychGatunkow.Add($"{kategoriaId}\u001f{gatunek.Nazwa}"))
                {
                    context.Gatunki.Add(new Gatunek { Nazwa = gatunek.Nazwa, KategoriaId = kategoriaId });
                }
            }

            var istniejaceCechy = await context.CechyKategorii
                .Select(c => new { c.KategoriaId, c.Nazwa })
                .ToListAsync();
            var kluczeIstniejacychCech = new HashSet<string>(
                istniejaceCechy.Select(c => $"{c.KategoriaId}\u001f{c.Nazwa}"),
                StringComparer.OrdinalIgnoreCase);

            foreach (var cecha in cechy)
            {
                if (identyfikatoryKategorii.TryGetValue(cecha.Kategoria, out var kategoriaId) &&
                    kluczeIstniejacychCech.Add($"{kategoriaId}\u001f{cecha.Nazwa}"))
                {
                    context.CechyKategorii.Add(new CechaKategorii
                    {
                        Nazwa = cecha.Nazwa,
                        DozwoloneWartosci = cecha.DozwoloneWartosci,
                        KategoriaId = kategoriaId
                    });
                }
            }

            await context.SaveChangesAsync();

            await SeedujZasobyDemonstracyjne(context, serviceProvider);
            await SeedujPostacieDemonstracyjne(context);
            await SeedujOcenyDemonstracyjne(context);
        }

        private static async Task SeedujZasobyDemonstracyjne(
            ApplicationDbContext context,
            IServiceProvider serviceProvider)
        {
            var zasobyDemo = ZasobDemo.Pobierz().ToList();
            var identyfikatoryKategorii = await context.Kategorie
                .ToDictionaryAsync(k => k.Nazwa, k => k.KategoriaId, StringComparer.OrdinalIgnoreCase);
            var identyfikatoryGatunkow = await context.Gatunki
                .Select(g => new { g.Id, g.KategoriaId, g.Nazwa })
                .ToListAsync();
            var identyfikatoryCech = (await context.CechyKategorii
                .Select(c => new { c.Id, c.KategoriaId, c.Nazwa })
                .ToListAsync())
                .Select(c => (Id: c.Id, KategoriaId: c.KategoriaId, Nazwa: c.Nazwa))
                .ToList();
            var kategorieDemo = zasobyDemo.Select(d => d.Kategoria).Distinct().ToArray();
            var istniejąceZasoby = await context.ZasobyCyfrowe
                .Include(z => z.CechyZasobu)
                    .ThenInclude(cz => cz.CechaKategorii)
                .Where(z => kategorieDemo.Contains(z.Kategoria.Nazwa))
                .ToListAsync();
            var zasobyPoTytule = istniejąceZasoby
                .GroupBy(z => $"{z.KategoriaId}\u001f{z.Tytul}", StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);
            var idRoliAdministratora = await context.Roles
                .Where(r => r.Name == "Admin")
                .Select(r => r.Id)
                .FirstOrDefaultAsync();
            var uzytkownikId = string.IsNullOrWhiteSpace(idRoliAdministratora)
                ? null
                : await context.UserRoles
                    .Where(r => r.RoleId == idRoliAdministratora)
                    .Select(r => r.UserId)
                    .FirstOrDefaultAsync();
            uzytkownikId ??= await context.Users
                .OrderBy(u => u.Id)
                .Select(u => u.Id)
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(uzytkownikId))
                return;

            var webRootPath = serviceProvider.GetRequiredService<IWebHostEnvironment>().WebRootPath;
            var katalogOkladek = Path.Combine(webRootPath, "images", "demo-covers");
            Directory.CreateDirectory(katalogOkladek);

            foreach (var demo in zasobyDemo)
            {
                if (!identyfikatoryKategorii.TryGetValue(demo.Kategoria, out var kategoriaId))
                    continue;

                var sciezkaPliku = Path.Combine(katalogOkladek, demo.NazwaOkladki);
                if (!File.Exists(sciezkaPliku))
                {
                    var svg = UtworzOkladkeSvg(demo);
                    await File.WriteAllTextAsync(sciezkaPliku, svg, new UTF8Encoding(false));
                }

                var kluczZasobu = $"{kategoriaId}\u001f{demo.Tytul}";
                var wartoscDatyPremiery = $"{demo.Rok:D4}-{demo.MiesiacPremiery:D2}";
                if (zasobyPoTytule.TryGetValue(kluczZasobu, out var istniejacyZasob))
                {
                    var cechaDatyPremiery = istniejacyZasob.CechyZasobu
                        .FirstOrDefault(cz => cz.CechaKategorii.Nazwa == "Data premiery");
                    if (cechaDatyPremiery == null)
                    {
                        DodajCeche(istniejacyZasob, "Data premiery", wartoscDatyPremiery, kategoriaId, identyfikatoryCech);
                    }
                    else if (cechaDatyPremiery.Wartosc == demo.Rok.ToString())
                    {
                        cechaDatyPremiery.Wartosc = wartoscDatyPremiery;
                    }

                    continue;
                }

                var zasob = new ZasobCyfrowy
                {
                    Tytul = demo.Tytul,
                    Opis = $"Pozycja demonstracyjna z gatunku {demo.Gatunek}, wydana w {demo.Rok} roku.",
                    SciezkaOkladki = $"/images/demo-covers/{demo.NazwaOkladki}",
                    Status = StatusZasobu.Zatwierdzony,
                    KategoriaId = kategoriaId,
                    UzytkownikId = uzytkownikId
                };

                var gatunek = identyfikatoryGatunkow.FirstOrDefault(g =>
                    g.KategoriaId == kategoriaId &&
                    string.Equals(g.Nazwa, demo.Gatunek, StringComparison.OrdinalIgnoreCase));
                if (gatunek != null)
                    zasob.GatunkiZasobu.Add(new GatunekZasobuCyfrowego { GatunekId = gatunek.Id });

                DodajCeche(zasob, "Data premiery", wartoscDatyPremiery, kategoriaId, identyfikatoryCech);
                var nazwaCechyTworcy = demo.Kategoria switch
                {
                    "GRA" => "Deweloper",
                    "FILM" => "Reżyser",
                    "SERIAL" => "Twórca",
                    "MUZYKA" => "Wykonawca",
                    _ => "Autor"
                };
                DodajCeche(zasob, nazwaCechyTworcy, demo.Tworca, kategoriaId, identyfikatoryCech);

                context.ZasobyCyfrowe.Add(zasob);
                zasobyPoTytule[kluczZasobu] = zasob;
            }

            await context.SaveChangesAsync();
        }

        // Tworzy zatwierdzone postacie demo i wiąże je z zasobami, które istnieją w katalogu.
        private static async Task SeedujPostacieDemonstracyjne(ApplicationDbContext context)
        {
            var przypisaniaDemo = PrzypisaniePostaciDemo.Pobierz();
            var zasoby = await context.ZasobyCyfrowe
                .Where(z => z.Status == StatusZasobu.Zatwierdzony)
                .Select(z => new { z.Id, z.Kategoria.Nazwa, z.Tytul })
                .ToListAsync();
            var zasobyPoKluczu = zasoby
                .GroupBy(z => KluczZasobu(z.Nazwa, z.Tytul), StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);
            var pasujacePrzypisania = przypisaniaDemo
                .Where(p => zasobyPoKluczu.ContainsKey(KluczZasobu(p.Kategoria, p.TytulZasobu)))
                .ToList();

            if (pasujacePrzypisania.Count == 0)
                return;

            var nazwyPostaci = pasujacePrzypisania
                .Select(p => p.NazwaPostaci)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
            var istniejacePostacie = await context.Postacie
                .Where(p => nazwyPostaci.Contains(p.ImieINazwisko))
                .ToListAsync();
            var zajeteNazwy = istniejacePostacie
                .Select(p => p.ImieINazwisko)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var nazwa in nazwyPostaci)
            {
                if (zajeteNazwy.Add(nazwa))
                {
                    context.Postacie.Add(new Postac
                    {
                        ImieINazwisko = nazwa,
                        Status = StatusZasobu.Zatwierdzony
                    });
                }
            }

            await context.SaveChangesAsync();

            var postaciePoNazwie = await context.Postacie
                .Where(p => nazwyPostaci.Contains(p.ImieINazwisko) &&
                            p.Status == StatusZasobu.Zatwierdzony)
                .ToListAsync();
            var idPostaciPoNazwie = postaciePoNazwie
                .GroupBy(p => p.ImieINazwisko, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);
            var idZasobow = pasujacePrzypisania
                .Select(p => zasobyPoKluczu[KluczZasobu(p.Kategoria, p.TytulZasobu)])
                .Distinct()
                .ToArray();
            var istniejaceRelacje = await context.PostacieZasobow
                .Where(pz => idZasobow.Contains(pz.ZasobCyfrowyId) &&
                             nazwyPostaci.Contains(pz.Postac.ImieINazwisko))
                .Select(pz => new { pz.ZasobCyfrowyId, pz.PostacId })
                .ToListAsync();
            var kluczeRelacji = istniejaceRelacje
                .Select(pz => $"{pz.ZasobCyfrowyId}\u001f{pz.PostacId}")
                .ToHashSet(StringComparer.Ordinal);

            foreach (var przypisanie in pasujacePrzypisania)
            {
                if (!idPostaciPoNazwie.TryGetValue(przypisanie.NazwaPostaci, out var postacId))
                    continue;

                var zasobId = zasobyPoKluczu[KluczZasobu(przypisanie.Kategoria, przypisanie.TytulZasobu)];
                if (!kluczeRelacji.Add($"{zasobId}\u001f{postacId}"))
                    continue;

                context.PostacieZasobow.Add(new PostacZasobu
                {
                    ZasobCyfrowyId = zasobId,
                    PostacId = postacId,
                    Rola = przypisanie.Rola,
                    StatusPrzypisania = StatusZasobu.Zatwierdzony
                });
            }

            await context.SaveChangesAsync();
        }

        private static string KluczZasobu(string kategoria, string tytul) =>
            $"{kategoria}\u001f{tytul}";

        private static async Task SeedujOcenyDemonstracyjne(ApplicationDbContext context)
        {
            var kategorieDemo = new[] { "FILM", "SERIAL", "KSIAZKA", "MUZYKA" };
            var identyfikatoryKategorii = await context.Kategorie
                .Where(k => kategorieDemo.Contains(k.Nazwa))
                .ToDictionaryAsync(k => k.Nazwa, k => k.KategoriaId, StringComparer.OrdinalIgnoreCase);
            var zasobyDemo = ZasobDemo.Pobierz().ToList();
            var kluczeDemo = zasobyDemo
                .Where(d => identyfikatoryKategorii.ContainsKey(d.Kategoria))
                .Select(d => $"{identyfikatoryKategorii[d.Kategoria]}\u001f{d.Tytul}")
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var zasoby = await context.ZasobyCyfrowe
                .Where(z => z.Status == StatusZasobu.Zatwierdzony && kategorieDemo.Contains(z.Kategoria.Nazwa))
                .Select(z => new { z.Id, z.KategoriaId, z.Tytul })
                .ToListAsync();
            zasoby = zasoby
                .Where(z => kluczeDemo.Contains($"{z.KategoriaId}\u001f{z.Tytul}"))
                .ToList();

            if (zasoby.Count == 0)
                return;

            const int liczbaUzytkownikowWidmo = 20;
            var uzytkownicyWidmo = new List<ApplicationUser>(liczbaUzytkownikowWidmo);
            for (var indeks = 1; indeks <= liczbaUzytkownikowWidmo; indeks++)
            {
                var numer = indeks.ToString("D2");
                var id = $"demo-rating-user-{numer}";
                var email = $"oceny.demo.{numer}@example.invalid";
                var uzytkownik = await context.Users.SingleOrDefaultAsync(u => u.Id == id);

                if (uzytkownik == null)
                {
                    uzytkownik = new ApplicationUser
                    {
                        Id = id,
                        UserName = $"demo_oceny_{numer}",
                        NormalizedUserName = $"DEMO_OCENY_{numer}",
                        Email = email,
                        NormalizedEmail = email.ToUpperInvariant(),
                        EmailConfirmed = false,
                        Pseudonim = $"Użytkownik demo {numer}",
                        SecurityStamp = Guid.NewGuid().ToString(),
                        ConcurrencyStamp = Guid.NewGuid().ToString(),
                        LockoutEnabled = true
                    };
                    context.Users.Add(uzytkownik);
                }

                uzytkownicyWidmo.Add(uzytkownik);
            }

            await context.SaveChangesAsync();

            var idZasobow = zasoby.Select(z => z.Id).ToArray();
            var idUzytkownikow = uzytkownicyWidmo.Select(u => u.Id).ToArray();
            var istniejaceOceny = await context.Oceny
                .Where(o => idZasobow.Contains(o.ZasobCyfrowyId) && idUzytkownikow.Contains(o.UzytkownikId))
                .Select(o => new { o.ZasobCyfrowyId, o.UzytkownikId })
                .ToListAsync();
            var kluczeOcen = istniejaceOceny
                .Select(o => $"{o.ZasobCyfrowyId}\u001f{o.UzytkownikId}")
                .ToHashSet(StringComparer.Ordinal);

            foreach (var zasob in zasoby)
            {
                var seed = ObliczStabilnySeed($"{zasob.KategoriaId}\u001f{zasob.Tytul}");
                var losowanie = new Random(seed);
                var liczbaOcen = losowanie.Next(5, 11);
                var wybraniUzytkownicy = uzytkownicyWidmo
                    .OrderBy(_ => losowanie.Next())
                    .Take(liczbaOcen);

                foreach (var uzytkownik in wybraniUzytkownicy)
                {
                    if (!kluczeOcen.Add($"{zasob.Id}\u001f{uzytkownik.Id}"))
                        continue;

                    context.Oceny.Add(new Ocena
                    {
                        ZasobCyfrowyId = zasob.Id,
                        UzytkownikId = uzytkownik.Id,
                        Wartosc = losowanie.Next(1, 11),
                        Status = 2,
                        DataWystawienia = DateTime.UtcNow.AddDays(-losowanie.Next(0, 731))
                    });
                }
            }

            await context.SaveChangesAsync();
        }

        private static int ObliczStabilnySeed(string wartosc)
        {
            unchecked
            {
                uint hash = 2166136261;
                foreach (var znak in wartosc)
                {
                    hash ^= znak;
                    hash *= 16777619;
                }

                return (int)hash;
            }
        }

        private static void DodajCeche(
            ZasobCyfrowy zasob,
            string nazwaCechy,
            string wartosc,
            int kategoriaId,
            IEnumerable<(int Id, int KategoriaId, string Nazwa)> definicjeCech)
        {
            var cecha = definicjeCech.FirstOrDefault(c =>
                c.KategoriaId == kategoriaId &&
                string.Equals(c.Nazwa, nazwaCechy, StringComparison.OrdinalIgnoreCase));
            if (cecha.Id > 0)
            {
                zasob.CechyZasobu.Add(new CechaKategoriiZasobuCyfrowego
                {
                    CechaKategoriiId = cecha.Id,
                    Wartosc = wartosc
                });
            }
        }

        private static string UtworzOkladkeSvg(ZasobDemo demo)
        {
            var (kolorPoczatkowy, kolorKonca, kolorAkcentu, etykieta) = demo.Kategoria switch
            {
                "GRA" => ("#0f1c2e", "#1f4e5f", "#5ce1e6", "GRA DEMO"),
                "FILM" => ("#101827", "#6d2038", "#f3bd69", "FILM DEMO"),
                "SERIAL" => ("#0b2633", "#28566a", "#f2a65a", "SERIAL DEMO"),
                "MUZYKA" => ("#19152e", "#523b73", "#6ce5c1", "MUZYKA DEMO"),
                _ => ("#201b2c", "#65445e", "#e9c87a", "KSIĄŻKA DEMO")
            };

            var linieTytulu = PodzielTytul(demo.Tytul, 19)
                .Take(4)
                .Select(linia => SecurityElement.Escape(linia) ?? string.Empty)
                .ToList();
            var rozmiarCzcionki = demo.Tytul.Length > 30 ? 34 : 42;
            var tekstTytulu = string.Join("", linieTytulu.Select((linia, indeks) =>
                $"<tspan x=\"52\" dy=\"{(indeks == 0 ? 0 : 1.16)}em\">{linia}</tspan>"));
            var wzor = demo.NazwaOkladki.Sum(znak => znak);

            return $"""
<svg xmlns="http://www.w3.org/2000/svg" width="600" height="900" viewBox="0 0 600 900">
<defs><linearGradient id="tlo" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="{kolorPoczatkowy}"/><stop offset="1" stop-color="{kolorKonca}"/></linearGradient><radialGradient id="blask"><stop stop-color="{kolorAkcentu}" stop-opacity=".76"/><stop offset="1" stop-color="{kolorAkcentu}" stop-opacity="0"/></radialGradient></defs>
<rect width="600" height="900" fill="url(#tlo)"/><circle cx="{160 + wzor % 270}" cy="{210 + wzor % 230}" r="250" fill="url(#blask)"/>
<path d="M0 650 L180 360 L300 560 L430 300 L600 600 L600 900 L0 900Z" fill="#07111b" opacity=".48"/><path d="M0 735 L170 520 L300 710 L455 430 L600 690" fill="none" stroke="{kolorAkcentu}" stroke-opacity=".65" stroke-width="5"/>
<circle cx="{420 + wzor % 80}" cy="{300 + wzor % 90}" r="68" fill="none" stroke="#ffffff" stroke-opacity=".22" stroke-width="2"/><path d="M65 165 H535" stroke="#ffffff" stroke-opacity=".4"/>
<text x="52" y="125" fill="#ffffff" fill-opacity=".78" font-family="Arial,sans-serif" font-size="20" letter-spacing="5">{etykieta}</text>
<text x="52" y="600" fill="#ffffff" font-family="Arial,sans-serif" font-size="{rozmiarCzcionki}" font-weight="700">{tekstTytulu}</text>
<path d="M52 760 H548" stroke="{kolorAkcentu}" stroke-width="3"/><text x="52" y="807" fill="#ffffff" fill-opacity=".78" font-family="Arial,sans-serif" font-size="21">{SecurityElement.Escape(demo.Tworca)}</text>
<text x="52" y="850" fill="#ffffff" fill-opacity=".6" font-family="Arial,sans-serif" font-size="18">{demo.Rok}  •  {SecurityElement.Escape(demo.Gatunek)}</text>
</svg>
""";
        }

        private static IEnumerable<string> PodzielTytul(string tytul, int limit)
        {
            var linia = new StringBuilder();
            foreach (var slowo in tytul.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            {
                if (linia.Length > 0 && linia.Length + slowo.Length + 1 > limit)
                {
                    yield return linia.ToString();
                    linia.Clear();
                }

                if (linia.Length > 0)
                    linia.Append(' ');
                linia.Append(slowo);
            }

            if (linia.Length > 0)
                yield return linia.ToString();
        }
    }
}
