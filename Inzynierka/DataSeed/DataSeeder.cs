using Inzynierka.Data;
using Inzynierka.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Inzynierka.DataSeed
{
    public static class DataSeeder
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();


            // 1. KATEGORIA: GRA
            if (!await context.Kategorie.AnyAsync(k => k.Nazwa.ToUpper() == "GRA"))
            {
                context.Kategorie.Add(new Kategoria { Nazwa = "GRA" });
                await context.SaveChangesAsync();
            }
            var kategoriaGraId = await context.Kategorie.Where(k => k.Nazwa == "GRA").Select(k => k.KategoriaId).FirstOrDefaultAsync();

            // 2. GATUNKI GIER (Pełny zestaw)
            var gatunkiGry = new[]
            {
                "RPG", "MMORPG", "Action RPG", "JRPG", "Strategia turowa (TBS)", "Strategia czasu rzeczywistego (RTS)",
                "Symulacja", "Symulacja menedżerska", "Symulator sportowy", "Survival", "Survival Horror", "Horror",
                "Karciana / Deckbuilder", "Visual Novel", "Strzelanka (FPS)", "Strzelanka (TPS)", "Shooter Looter",
                "Action-Adventure", "Soulslike", "Roguelike", "Roguelite", "Hack and slash", "Bijatyka",
                "MOBA", "Tower Defense", "Metroidvania", "Platformówka 2D", "Platformówka 3D", "Wyścigi zręcznościowe",
                "Symulator wyścigowy", "Sportowa", "Puzzle / Logiczna", "Sandbox", "Battle Royale", "Auto Battler",
                "Gacha", "Party Game", "Rhythm / Muzyczna", "Zarządzanie miastem (City Builder)", "Monster Catcher", "Stealth", "Indie"
            };

            foreach (var g in gatunkiGry)
            {
                if (!await context.Gatunki.AnyAsync(x => x.Nazwa == g && x.KategoriaId == kategoriaGraId))
                    context.Gatunki.Add(new Gatunek { Nazwa = g, KategoriaId = kategoriaGraId });
            }

            // 3. WSZYSTKIE CECHY SZCZEGÓŁOWE Z FORMULARZA
            var definicjeCech = new List<CechaKategorii>
            {
                new CechaKategorii { Nazwa = "Platforma", DozwoloneWartosci = "PC,PS4,PS5,XBOX ONE,XBOX Series X/S,Nintendo Switch,Mobile", KategoriaId = kategoriaGraId },
                new CechaKategorii { Nazwa = "Tryb gry", DozwoloneWartosci = "SinglePlayer,MultiPlayer,Co-Op,MMO", KategoriaId = kategoriaGraId },
                new CechaKategorii { Nazwa = "Klasyfikacja wiekowa", DozwoloneWartosci = "PEGI 3,PEGI 7,PEGI 12,PEGI 16,PEGI 18", KategoriaId = kategoriaGraId },
                new CechaKategorii { Nazwa = "Polska wersja językowa", DozwoloneWartosci = "Brak,Tylko Napisy,Pełny Dubbing", KategoriaId = kategoriaGraId },
                new CechaKategorii { Nazwa = "Model biznesowy", DozwoloneWartosci = "Kup by zagrać (B2P),Free to Play (F2P),Abonament", KategoriaId = kategoriaGraId },
                new CechaKategorii { Nazwa = "Deweloper", DozwoloneWartosci = null, KategoriaId = kategoriaGraId },
                new CechaKategorii { Nazwa = "Wydawca", DozwoloneWartosci = null, KategoriaId = kategoriaGraId },
                new CechaKategorii { Nazwa = "Data premiery", DozwoloneWartosci = null, KategoriaId = kategoriaGraId },
                new CechaKategorii { Nazwa = "Silnik gry", DozwoloneWartosci = null, KategoriaId = kategoriaGraId }
            };

            foreach (var c in definicjeCech)
            {
                if (!await context.CechyKategorii.AnyAsync(x => x.Nazwa == c.Nazwa && x.KategoriaId == kategoriaGraId))
                    context.CechyKategorii.Add(c);
            }
            await context.SaveChangesAsync();

            var slownikGatunkow = await context.Gatunki.Where(g => g.KategoriaId == kategoriaGraId).ToDictionaryAsync(g => g.Nazwa, g => g.Id);
            var slownikCech = await context.CechyKategorii.Where(c => c.KategoriaId == kategoriaGraId).ToDictionaryAsync(c => c.Nazwa, c => c.Id);

            var adminId = await context.Users.Where(u => u.Email == "damian.pakosinski@gmail.com").Select(u => u.Id).FirstOrDefaultAsync();
            if (string.IsNullOrEmpty(adminId)) return;

            // --- SUPER GENERATOR GIER Z CECHAMI I OKŁADKAMI ---
            // --- SUPER GENERATOR GIER Z PRAWDZIWYMI OKŁADKAMI ---
            ZasobCyfrowy ZbudujGre(string tytul, string opis, string okladka, string[] gatunki, string platformy, string tryby, string pegi, string jezyk, string modelBiz, string deweloper, string wydawca, string dataPrem, string silnik)
            {
                var gra = new ZasobCyfrowy
                {
                    Tytul = tytul,
                    Opis = opis,
                    SciezkaOkladki = okladka, // Prawdziwy link z serwerów Steam/IGDB
                    Status = StatusZasobu.Zatwierdzony,
                    KategoriaId = kategoriaGraId,
                    UzytkownikId = adminId,
                    GatunkiZasobu = new List<GatunekZasobuCyfrowego>(),
                    CechyZasobu = new List<CechaKategoriiZasobuCyfrowego>()
                };

                foreach (var g in gatunki)
                {
                    if (slownikGatunkow.TryGetValue(g, out int gId))
                        gra.GatunkiZasobu.Add(new GatunekZasobuCyfrowego { GatunekId = gId });
                }

                void DodajCeche(string nazwaCechy, string wartosc)
                {
                    if (!string.IsNullOrEmpty(wartosc) && slownikCech.TryGetValue(nazwaCechy, out int cId))
                        gra.CechyZasobu.Add(new CechaKategoriiZasobuCyfrowego { CechaKategoriiId = cId, Wartosc = wartosc });
                }

                DodajCeche("Platforma", platformy);
                DodajCeche("Tryb gry", tryby);
                DodajCeche("Klasyfikacja wiekowa", pegi);
                DodajCeche("Polska wersja językowa", jezyk);
                DodajCeche("Model biznesowy", modelBiz);
                DodajCeche("Deweloper", deweloper);
                DodajCeche("Wydawca", wydawca);
                DodajCeche("Data premiery", dataPrem);
                DodajCeche("Silnik gry", silnik);

                return gra;
            }

            // 4. POTĘŻNA BAZA GIER (Z oficjalnymi okładkami)
            if (!await context.ZasobyCyfrowe.AnyAsync())
            {
                var gry = new List<ZasobCyfrowy>
                {
                    ZbudujGre("Wiedźmin 3: Dziki Gon", "Geralt z Rivii szuka Dziecka Niespodzianki.", "https://steamcdn-a.akamaihd.net/steam/apps/292030/library_600x900.jpg", new[]{"Action RPG", "RPG"}, "PC,PS4,PS5,XBOX ONE,XBOX Series X/S,Nintendo Switch", "SinglePlayer", "PEGI 18", "Pełny Dubbing", "Kup by zagrać (B2P)", "CD Projekt RED", "CD Projekt", "2015", "REDengine 3"),
                    ZbudujGre("Football Manager 2026", "Zarządzaj taktyką i transferami. Prowadź FC Barcelonę do Ligi Mistrzów.", "https://steamcdn-a.akamaihd.net/steam/apps/2252570/library_600x900.jpg", new[]{"Symulacja menedżerska", "Sportowa"}, "PC,PS5,XBOX Series X/S", "SinglePlayer", "PEGI 3", "Tylko Napisy", "Kup by zagrać (B2P)", "Sports Interactive", "SEGA", "2025", "Unity"),
                    ZbudujGre("World of Warcraft", "Legendarny MMORPG, idealny do gry w specjalizacji Mistweaver.", "https://images.igdb.com/igdb/image/upload/t_cover_big/co1x77.png", new[]{"MMORPG", "RPG"}, "PC", "MMO,MultiPlayer", "PEGI 12", "Brak", "Abonament", "Blizzard Entertainment", "Blizzard", "2004", "WoW Engine"),
                    ZbudujGre("Palworld", "Survival (wersja 1.0) ze skalowaniem zdrowia bossów zależnie od liczby graczy. Optymalizuj stworki pod prędkość ruchu.", "https://steamcdn-a.akamaihd.net/steam/apps/1623730/library_600x900.jpg", new[]{"Survival", "Action-Adventure"}, "PC,XBOX Series X/S", "SinglePlayer,MultiPlayer,Co-Op", "PEGI 12", "Tylko Napisy", "Kup by zagrać (B2P)", "Pocketpair", "Pocketpair", "2024", "Unreal Engine 5"),
                    ZbudujGre("Soukoku no Arterial", "Strategiczna gra karciana RPG z elementami japońskiej visual novel.", "https://placehold.co/400x600/1c1c1c/3d85c6?font=montserrat&text=Soukoku+no+Arterial", new[]{"Karciana / Deckbuilder", "Visual Novel", "RPG"}, "PC", "SinglePlayer", "PEGI 18", "Brak", "Kup by zagrać (B2P)", "Eushully", "Eushully", "2012", "AGE Engine"),

                    ZbudujGre("Cyberpunk 2077", "V walczy o przetrwanie w futurystycznym Night City.", "https://steamcdn-a.akamaihd.net/steam/apps/1091500/library_600x900.jpg", new[]{"Action RPG", "Strzelanka (FPS)"}, "PC,PS5,XBOX Series X/S", "SinglePlayer", "PEGI 18", "Pełny Dubbing", "Kup by zagrać (B2P)", "CD Projekt RED", "CD Projekt", "2020", "REDengine 4"),
                    ZbudujGre("Elden Ring", "Zostań Eldeńskim Władcą w Ziemiach Pomiędzy.", "https://steamcdn-a.akamaihd.net/steam/apps/1245620/library_600x900.jpg", new[]{"Action RPG", "Soulslike"}, "PC,PS4,PS5,XBOX ONE,XBOX Series X/S", "SinglePlayer,Co-Op", "PEGI 16", "Tylko Napisy", "Kup by zagrać (B2P)", "FromSoftware", "Bandai Namco", "2022", "Souls Engine"),
                    ZbudujGre("Counter-Strike 2", "Kultowa strzelanka taktyczna w nowej odsłonie.", "https://steamcdn-a.akamaihd.net/steam/apps/730/library_600x900.jpg", new[]{"Strzelanka (FPS)"}, "PC", "MultiPlayer", "PEGI 18", "Tylko Napisy", "Free to Play (F2P)", "Valve", "Valve", "2023", "Source 2"),
                    ZbudujGre("League of Legends", "Największa gra MOBA na świecie z setkami bohaterów.", "https://images.igdb.com/igdb/image/upload/t_cover_big/co49wj.png", new[]{"MOBA", "Strategia czasu rzeczywistego (RTS)"}, "PC", "MultiPlayer", "PEGI 12", "Pełny Dubbing", "Free to Play (F2P)", "Riot Games", "Riot Games", "2009", "LoL Engine"),
                    ZbudujGre("Minecraft", "Nieskończony świat z klocków.", "https://images.igdb.com/igdb/image/upload/t_cover_big/co49x5.png", new[]{"Survival", "Sandbox"}, "PC,PS4,PS5,XBOX ONE,Nintendo Switch,Mobile", "SinglePlayer,MultiPlayer,Co-Op", "PEGI 7", "Tylko Napisy", "Kup by zagrać (B2P)", "Mojang", "Xbox", "2011", "Bedrock / Java"),
                    ZbudujGre("Stardew Valley", "Zarządzanie odziedziczoną farmą i relacje w Pelican Town.", "https://steamcdn-a.akamaihd.net/steam/apps/413150/library_600x900.jpg", new[]{"Symulacja", "Indie", "RPG"}, "PC,PS4,XBOX ONE,Nintendo Switch,Mobile", "SinglePlayer,Co-Op", "PEGI 7", "Brak", "Kup by zagrać (B2P)", "ConcernedApe", "ConcernedApe", "2016", "XNA"),
                    ZbudujGre("Hollow Knight", "Arcydzieło gatunku Metroidvania w owadzim królestwie.", "https://steamcdn-a.akamaihd.net/steam/apps/367520/library_600x900.jpg", new[]{"Metroidvania", "Platformówka 2D", "Indie"}, "PC,PS4,XBOX ONE,Nintendo Switch", "SinglePlayer", "PEGI 7", "Tylko Napisy", "Kup by zagrać (B2P)", "Team Cherry", "Team Cherry", "2017", "Unity"),
                    ZbudujGre("Hades", "Ucieczka z mitycznych podziemi w dynamicznym roguelite.", "https://steamcdn-a.akamaihd.net/steam/apps/1145360/library_600x900.jpg", new[]{"Roguelite", "Hack and slash", "Indie"}, "PC,PS4,PS5,XBOX ONE,XBOX Series X/S,Nintendo Switch", "SinglePlayer", "PEGI 12", "Tylko Napisy", "Kup by zagrać (B2P)", "Supergiant Games", "Supergiant", "2020", "PhyreEngine"),
                    ZbudujGre("Grand Theft Auto V", "Trzech kryminalistów robi skoki w Los Santos.", "https://steamcdn-a.akamaihd.net/steam/apps/271590/library_600x900.jpg", new[]{"Action-Adventure", "Strzelanka (TPS)"}, "PC,PS4,PS5,XBOX ONE,XBOX Series X/S", "SinglePlayer,MultiPlayer", "PEGI 18", "Tylko Napisy", "Kup by zagrać (B2P)", "Rockstar North", "Rockstar Games", "2013", "RAGE"),
                    ZbudujGre("Red Dead Redemption 2", "Epoka Dzikiego Zachodu zmierza ku końcowi.", "https://steamcdn-a.akamaihd.net/steam/apps/1174180/library_600x900.jpg", new[]{"Action-Adventure", "Strzelanka (TPS)"}, "PC,PS4,XBOX ONE", "SinglePlayer,MultiPlayer", "PEGI 18", "Tylko Napisy", "Kup by zagrać (B2P)", "Rockstar Studios", "Rockstar Games", "2018", "RAGE"),
                    ZbudujGre("Baldur's Gate 3", "Epicka przygoda oparta na systemie D&D.", "https://steamcdn-a.akamaihd.net/steam/apps/1086940/library_600x900.jpg", new[]{"RPG", "Strategia turowa (TBS)"}, "PC,PS5,XBOX Series X/S", "SinglePlayer,Co-Op", "PEGI 18", "Tylko Napisy", "Kup by zagrać (B2P)", "Larian Studios", "Larian Studios", "2023", "Divinity 4.0"),
                    ZbudujGre("The Legend of Zelda: Breath of the Wild", "Rewolucja w otwartych światach.", "https://images.igdb.com/igdb/image/upload/t_cover_big/co3p2d.png", new[]{"Action-Adventure", "RPG"}, "Nintendo Switch", "SinglePlayer", "PEGI 12", "Brak", "Kup by zagrać (B2P)", "Nintendo", "Nintendo", "2017", "LunchPack"),
                    ZbudujGre("Valorant", "Taktyczny hero shooter od Riot Games.", "https://images.igdb.com/igdb/image/upload/t_cover_big/co2mvt.png", new[]{"Strzelanka (FPS)"}, "PC", "MultiPlayer", "PEGI 16", "Pełny Dubbing", "Free to Play (F2P)", "Riot Games", "Riot Games", "2020", "Unreal Engine 4"),
                    ZbudujGre("Celeste", "Trudna platformówka o walce z depresją.", "https://steamcdn-a.akamaihd.net/steam/apps/504230/library_600x900.jpg", new[]{"Platformówka 2D", "Indie"}, "PC,PS4,XBOX ONE,Nintendo Switch", "SinglePlayer", "PEGI 7", "Brak", "Kup by zagrać (B2P)", "Extremely OK", "Extremely OK", "2018", "XNA"),
                    ZbudujGre("Terraria", "Kopanie i walka z bossami w 2D.", "https://steamcdn-a.akamaihd.net/steam/apps/105600/library_600x900.jpg", new[]{"Survival", "Sandbox", "Indie"}, "PC,PS4,PS5,XBOX ONE,Nintendo Switch,Mobile", "SinglePlayer,Co-Op", "PEGI 12", "Tylko Napisy", "Kup by zagrać (B2P)", "Re-Logic", "Re-Logic", "2011", "XNA")
                };

                context.ZasobyCyfrowe.AddRange(gry);
                await context.SaveChangesAsync();

                // 5. DODATKI I DLC (Z prawdziwymi okładkami)
                var zapisaneGry = await context.ZasobyCyfrowe.ToDictionaryAsync(z => z.Tytul, z => z.Id);
                var dlcList = new List<ZasobCyfrowy>();

                if (zapisaneGry.ContainsKey("Wiedźmin 3: Dziki Gon"))
                {
                    var dlcW3 = ZbudujGre("Wiedźmin 3: Krew i Wino", "Kraina Toussaint wolna od wojny.", "https://steamcdn-a.akamaihd.net/steam/apps/378648/library_600x900.jpg", new[] { "Action RPG" }, "PC,PS4,PS5,XBOX ONE", "SinglePlayer", "PEGI 18", "Pełny Dubbing", "Kup by zagrać (B2P)", "CD Projekt RED", "CD Projekt", "2016", "REDengine 3");
                    dlcW3.ZasobNadrzednyId = zapisaneGry["Wiedźmin 3: Dziki Gon"];
                    dlcList.Add(dlcW3);
                }

                if (zapisaneGry.ContainsKey("World of Warcraft"))
                {
                    var dlcWow = ZbudujGre("World of Warcraft: The War Within", "Początek The Worldsoul Saga.", "https://images.igdb.com/igdb/image/upload/t_cover_big/co88h1.png", new[] { "MMORPG" }, "PC", "MMO", "PEGI 12", "Brak", "Abonament", "Blizzard", "Blizzard", "2024", "WoW Engine");
                    dlcWow.ZasobNadrzednyId = zapisaneGry["World of Warcraft"];
                    dlcList.Add(dlcWow);
                }

                if (zapisaneGry.ContainsKey("Cyberpunk 2077"))
                {
                    var dlcCp = ZbudujGre("Cyberpunk 2077: Phantom Liberty", "Szpiegowski thriller w Dogtown.", "https://steamcdn-a.akamaihd.net/steam/apps/2138330/library_600x900.jpg", new[] { "Action RPG", "Strzelanka (FPS)" }, "PC,PS5,XBOX Series X/S", "SinglePlayer", "PEGI 18", "Pełny Dubbing", "Kup by zagrać (B2P)", "CD Projekt RED", "CD Projekt", "2023", "REDengine 4");
                    dlcCp.ZasobNadrzednyId = zapisaneGry["Cyberpunk 2077"];
                    dlcList.Add(dlcCp);
                }

                context.ZasobyCyfrowe.AddRange(dlcList);
                await context.SaveChangesAsync();

                var maxZasobId = await context.ZasobyCyfrowe.MaxAsync(z => (int?)z.Id) ?? 0;
                if (maxZasobId > 0)
                {
                    await context.Database.ExecuteSqlRawAsync($"SELECT setval('\"ZasobyCyfrowe_Id_seq\"', {maxZasobId});");
                }
            }

            // 6. GENEROWANIE UŻYTKOWNIKÓW I OCEN W CELACH STATYSTYCZNYCH
            if (!await context.Oceny.AnyAsync())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var aktywniIds = new List<string> { adminId };

                for (int i = 1; i <= 10; i++)
                {
                    string email = $"tester{i}@biblioteka.pl";
                    var user = await userManager.FindByEmailAsync(email);
                    if (user == null)
                    {
                        user = new ApplicationUser { UserName = email, Email = email, Pseudonim = $"Gracz_{i}", EmailConfirmed = true };
                        await userManager.CreateAsync(user, "TestoweHaslo123!");
                    }
                    aktywniIds.Add(user.Id);
                }

                var wszystkieGry = await context.ZasobyCyfrowe.ToListAsync();
                var random = new Random();
                var ocenyDoDodania = new List<Ocena>();

                foreach (var gra in wszystkieGry)
                {
                    int iloscGlosow = random.Next(3, aktywniIds.Count + 1);
                    var losowiTesterzy = aktywniIds.OrderBy(x => random.Next()).Take(iloscGlosow).ToList();

                    foreach (var uId in losowiTesterzy)
                    {
                        int ocena = random.Next(6, 11);
                        int status = random.Next(1, 6);
                        if ((status == 5 || status == 1) && random.Next(0, 2) == 0) ocena = 0;

                        ocenyDoDodania.Add(new Ocena
                        {
                            ZasobCyfrowyId = gra.Id,
                            UzytkownikId = uId,
                            Wartosc = ocena,
                            Status = status,
                            DataWystawienia = DateTime.UtcNow.AddDays(-random.Next(1, 100))
                        });
                    }
                }

                context.Oceny.AddRange(ocenyDoDodania);
                await context.SaveChangesAsync();

                var maxOcenaId = await context.Oceny.MaxAsync(o => (int?)o.Id) ?? 0;
                if (maxOcenaId > 0)
                {
                    await context.Database.ExecuteSqlRawAsync($"SELECT setval('\"Oceny_Id_seq\"', {maxOcenaId});");
                }
            }
            // 7. AKTUALIZACJA SAMYCH OKŁADEK (Bez usuwania bazy)
            var gryWBazie = await context.ZasobyCyfrowe.ToListAsync();

            if (gryWBazie.Any())
            {
                var noweOkladki = new Dictionary<string, string>
                {
                    { "Wiedźmin 3: Dziki Gon", "https://steamcdn-a.akamaihd.net/steam/apps/292030/library_600x900.jpg" },
                    { "Football Manager 2026", "https://steamcdn-a.akamaihd.net/steam/apps/2252570/library_600x900.jpg" },
                    { "World of Warcraft", "https://images.igdb.com/igdb/image/upload/t_cover_big/co1x77.png" },
                    { "Palworld", "https://steamcdn-a.akamaihd.net/steam/apps/1623730/library_600x900.jpg" },
                    { "Soukoku no Arterial", "https://placehold.co/400x600/1c1c1c/3d85c6?font=montserrat&text=Soukoku+no+Arterial" },
                    { "Cyberpunk 2077", "https://steamcdn-a.akamaihd.net/steam/apps/1091500/library_600x900.jpg" },
                    { "Elden Ring", "https://steamcdn-a.akamaihd.net/steam/apps/1245620/library_600x900.jpg" },
                    { "Counter-Strike 2", "https://steamcdn-a.akamaihd.net/steam/apps/730/library_600x900.jpg" },
                    { "League of Legends", "https://images.igdb.com/igdb/image/upload/t_cover_big/co49wj.png" },
                    { "Minecraft", "https://images.igdb.com/igdb/image/upload/t_cover_big/co49x5.png" },
                    { "Stardew Valley", "https://steamcdn-a.akamaihd.net/steam/apps/413150/library_600x900.jpg" },
                    { "Hollow Knight", "https://steamcdn-a.akamaihd.net/steam/apps/367520/library_600x900.jpg" },
                    { "Hades", "https://steamcdn-a.akamaihd.net/steam/apps/1145360/library_600x900.jpg" },
                    { "Grand Theft Auto V", "https://steamcdn-a.akamaihd.net/steam/apps/271590/library_600x900.jpg" },
                    { "Red Dead Redemption 2", "https://steamcdn-a.akamaihd.net/steam/apps/1174180/library_600x900.jpg" },
                    { "Baldur's Gate 3", "https://steamcdn-a.akamaihd.net/steam/apps/1086940/library_600x900.jpg" },
                    { "The Legend of Zelda: Breath of the Wild", "https://images.igdb.com/igdb/image/upload/t_cover_big/co3p2d.png" },
                    { "Valorant", "https://images.igdb.com/igdb/image/upload/t_cover_big/co2mvt.png" },
                    { "Celeste", "https://steamcdn-a.akamaihd.net/steam/apps/504230/library_600x900.jpg" },
                    { "Terraria", "https://steamcdn-a.akamaihd.net/steam/apps/105600/library_600x900.jpg" },
                    { "Wiedźmin 3: Krew i Wino", "https://steamcdn-a.akamaihd.net/steam/apps/378648/library_600x900.jpg" },
                    { "World of Warcraft: The War Within", "https://images.igdb.com/igdb/image/upload/t_cover_big/co88h1.png" },
                    { "Cyberpunk 2077: Phantom Liberty", "https://steamcdn-a.akamaihd.net/steam/apps/2138330/library_600x900.jpg" }
                };

                bool zaktualizowano = false;

                foreach (var gra in gryWBazie)
                {
                    // Jeśli tytuł z bazy znajduje się w naszym słowniku nowych okładek
                    if (noweOkladki.TryGetValue(gra.Tytul, out string nowyLink))
                    {
                        // Zmieniamy okładkę tylko, jeśli jest pusta lub inna niż ta ze słownika
                        if (gra.SciezkaOkladki != nowyLink)
                        {
                            gra.SciezkaOkladki = nowyLink;
                            zaktualizowano = true;
                        }
                    }
                }

                // Zapisujemy wszystkie zmiany na raz
                if (zaktualizowano)
                {
                    await context.SaveChangesAsync();
                }
            }
        }
    }
}