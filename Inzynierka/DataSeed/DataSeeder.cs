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

            await context.Database.EnsureCreatedAsync();

            // 1. KATEGORIA: GRA
            if (!await context.Kategorie.AnyAsync(k => k.Nazwa.ToUpper() == "GRA"))
            {
                context.Kategorie.Add(new Kategoria { Nazwa = "GRA" });
                await context.SaveChangesAsync();
            }
            var kategoriaGraId = await context.Kategorie.Where(k => k.Nazwa == "GRA").Select(k => k.KategoriaId).FirstOrDefaultAsync();

            // 2. GATUNKI GIER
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

            // 3. CECHY SZCZEGÓŁOWE DLA GIER
            var definicjeCech = new List<CechaKategorii>
            {
                new CechaKategorii { Nazwa = "Platforma", DozwoloneWartosci = "PC,PS4,PS5,XBOX ONE,XBOX Series X/S,Nintendo Switch,Mobile", KategoriaId = kategoriaGraId },
                new CechaKategorii { Nazwa = "Tryb gry", DozwoloneWartosci = "SinglePlayer,MultiPlayer,Co-Op,MMO", KategoriaId = kategoriaGraId },
                new CechaKategorii { Nazwa = "Klasyfikacja wiekowa", DozwoloneWartosci = "PEGI 3,PEGI 7,PEGI 12,PEGI 16,PEGI 18", KategoriaId = kategoriaGraId }
            };

            foreach (var c in definicjeCech)
            {
                if (!await context.CechyKategorii.AnyAsync(x => x.Nazwa == c.Nazwa && x.KategoriaId == kategoriaGraId))
                    context.CechyKategorii.Add(c);
            }
            await context.SaveChangesAsync();

            // Słowniki pomocnicze do szybkiego przypisywania ID w pamięci
            var slownikGatunkow = await context.Gatunki.Where(g => g.KategoriaId == kategoriaGraId).ToDictionaryAsync(g => g.Nazwa, g => g.Id);
            var slownikCech = await context.CechyKategorii.Where(c => c.KategoriaId == kategoriaGraId).ToDictionaryAsync(c => c.Nazwa, c => c.Id);

            // 4. POBRANIE ADMINA DO PRZYPISANIA AUTORSTWA
            var adminId = await context.Users.Where(u => u.Email == "damian.pakosinski@gmail.com").Select(u => u.Id).FirstOrDefaultAsync();
            if (string.IsNullOrEmpty(adminId)) return;

            // --- FUNKCJA POMOCNICZA DO GENEROWANIA GIER Z TAGAMI ---
            ZasobCyfrowy ZbudujGre(string tytul, string opis, string[] gatunki, string platformy, string tryby, string pegi)
            {
                var gra = new ZasobCyfrowy
                {
                    Tytul = tytul,
                    Opis = opis,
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

                if (!string.IsNullOrEmpty(platformy) && slownikCech.TryGetValue("Platforma", out int pId))
                    gra.CechyZasobu.Add(new CechaKategoriiZasobuCyfrowego { CechaKategoriiId = pId, Wartosc = platformy });

                if (!string.IsNullOrEmpty(tryby) && slownikCech.TryGetValue("Tryb gry", out int tId))
                    gra.CechyZasobu.Add(new CechaKategoriiZasobuCyfrowego { CechaKategoriiId = tId, Wartosc = tryby });

                if (!string.IsNullOrEmpty(pegi) && slownikCech.TryGetValue("Klasyfikacja wiekowa", out int pegiId))
                    gra.CechyZasobu.Add(new CechaKategoriiZasobuCyfrowego { CechaKategoriiId = pegiId, Wartosc = pegi });

                return gra;
            }

            // 5. GENEROWANIE GIER
            if (!await context.ZasobyCyfrowe.AnyAsync())
            {
                var gry = new List<ZasobCyfrowy>
                {
                    // Twoje główne tytuły
                    ZbudujGre("Football Manager 2026", "Zarządzaj klubem piłkarskim, taktyką i transferami. Idealna do prowadzenia kariery FC Barceloną.", new[]{"Symulacja menedżerska", "Sportowa"}, "PC,PS5,XBOX Series X/S", "SinglePlayer", "PEGI 3"),
                    ZbudujGre("World of Warcraft", "Legendarny MMORPG od Blizzarda. Doskonała dla klas rzucających czary lub leczących sojuszników.", new[]{"MMORPG", "RPG"}, "PC", "MMO,MultiPlayer", "PEGI 12"),
                    ZbudujGre("Palworld", "Gra survivalowa z elementami łapania stworków, optymalizacją bazy i systemem krzyżowania genów.", new[]{"Survival", "Monster Catcher", "Action-Adventure"}, "PC,XBOX Series X/S", "SinglePlayer,MultiPlayer,Co-Op", "PEGI 12"),
                    ZbudujGre("Soukoku no Arterial", "Strategiczna gra karciana połączona z japońską visual novel.", new[]{"Karciana / Deckbuilder", "Visual Novel", "RPG"}, "PC", "SinglePlayer", "PEGI 18"),
                    
                    // Klasyki i hity
                    ZbudujGre("Wiedźmin 3: Dziki Gon", "Geralt z Rivii szuka Dziecka Niespodzianki.", new[]{"Action RPG", "RPG"}, "PC,PS4,PS5,XBOX ONE,XBOX Series X/S,Nintendo Switch", "SinglePlayer", "PEGI 18"),
                    ZbudujGre("Celeste", "Niezwykle trudna platformówka o walce z depresją.", new[]{"Platformówka 2D", "Indie"}, "PC,PS4,XBOX ONE,Nintendo Switch", "SinglePlayer", "PEGI 7"),
                    ZbudujGre("Cyberpunk 2077", "V walczy o przetrwanie w futurystycznym Night City.", new[]{"Action RPG", "Strzelanka (FPS)"}, "PC,PS5,XBOX Series X/S", "SinglePlayer", "PEGI 18"),
                    ZbudujGre("Elden Ring", "Zostań Eldeńskim Władcą w Ziemiach Pomiędzy.", new[]{"Action RPG", "Soulslike"}, "PC,PS4,PS5,XBOX ONE,XBOX Series X/S", "SinglePlayer,Co-Op", "PEGI 16"),
                    ZbudujGre("Hollow Knight", "Arcydzieło gatunku Metroidvania w owadzim królestwie.", new[]{"Metroidvania", "Platformówka 2D", "Indie", "Soulslike"}, "PC,PS4,XBOX ONE,Nintendo Switch", "SinglePlayer", "PEGI 7"),
                    ZbudujGre("Counter-Strike 2", "Kultowa strzelanka taktyczna w nowej odsłonie na silniku Source 2.", new[]{"Strzelanka (FPS)"}, "PC", "MultiPlayer", "PEGI 18"),
                    ZbudujGre("League of Legends", "Największa gra MOBA na świecie z setkami bohaterów.", new[]{"MOBA", "Strategia czasu rzeczywistego (RTS)"}, "PC", "MultiPlayer", "PEGI 12"),
                    ZbudujGre("Minecraft", "Nieskończony, generowany proceduralnie świat z klocków.", new[]{"Survival", "Sandbox"}, "PC,PS4,PS5,XBOX ONE,Nintendo Switch,Mobile", "SinglePlayer,MultiPlayer,Co-Op", "PEGI 7"),
                    ZbudujGre("Stardew Valley", "Zarządzanie odziedziczoną farmą i relacje z mieszkańcami Pelican Town.", new[]{"Symulacja", "Indie", "RPG"}, "PC,PS4,XBOX ONE,Nintendo Switch,Mobile", "SinglePlayer,Co-Op", "PEGI 7"),
                    ZbudujGre("Hades", "Ucieczka z mitycznych podziemi w dynamicznym roguelite.", new[]{"Roguelite", "Hack and slash", "Indie"}, "PC,PS4,PS5,XBOX ONE,XBOX Series X/S,Nintendo Switch", "SinglePlayer", "PEGI 12"),
                    ZbudujGre("The Legend of Zelda: Breath of the Wild", "Rewolucja w gatunku gier z otwartym światem.", new[]{"Action-Adventure", "RPG"}, "Nintendo Switch", "SinglePlayer", "PEGI 12")
                };

                context.ZasobyCyfrowe.AddRange(gry);
                await context.SaveChangesAsync();

                // --- DODATKI I DLC (Z przypisaniem do wygenerowanych podstawek) ---
                var zapisaneGry = await context.ZasobyCyfrowe.ToDictionaryAsync(z => z.Tytul, z => z.Id);

                var dlcList = new List<ZasobCyfrowy>();

                if (zapisaneGry.ContainsKey("Wiedźmin 3: Dziki Gon"))
                {
                    var dlcW3 = ZbudujGre("Wiedźmin 3: Krew i Wino", "Kraina Toussaint wolna od wojny.", new[] { "Action RPG" }, "PC,PS4,PS5,XBOX ONE", "SinglePlayer", "PEGI 18");
                    dlcW3.ZasobNadrzednyId = zapisaneGry["Wiedźmin 3: Dziki Gon"];
                    dlcList.Add(dlcW3);
                }

                if (zapisaneGry.ContainsKey("World of Warcraft"))
                {
                    var dlcWow = ZbudujGre("World of Warcraft: The War Within", "Początek The Worldsoul Saga.", new[] { "MMORPG" }, "PC", "MMO,MultiPlayer", "PEGI 12");
                    dlcWow.ZasobNadrzednyId = zapisaneGry["World of Warcraft"];
                    dlcList.Add(dlcWow);
                }

                if (zapisaneGry.ContainsKey("Cyberpunk 2077"))
                {
                    var dlcCp = ZbudujGre("Cyberpunk 2077: Phantom Liberty", "Szpiegowski thriller w Dogtown.", new[] { "Action RPG", "Strzelanka (FPS)" }, "PC,PS5,XBOX Series X/S", "SinglePlayer", "PEGI 18");
                    dlcCp.ZasobNadrzednyId = zapisaneGry["Cyberpunk 2077"];
                    dlcList.Add(dlcCp);
                }

                context.ZasobyCyfrowe.AddRange(dlcList);
                await context.SaveChangesAsync();

                // Naprawa liczników PostgreSQL
                var maxZasobId = await context.ZasobyCyfrowe.MaxAsync(z => (int?)z.Id) ?? 0;
                if (maxZasobId > 0)
                {
                    await context.Database.ExecuteSqlRawAsync($"SELECT setval('\"ZasobyCyfrowe_Id_seq\"', {maxZasobId});");
                }
            }

            // 6. GENEROWANIE UŻYTKOWNIKÓW TESTOWYCH I OCEN
            if (!await context.Oceny.AnyAsync())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var aktywniUzytkownicyIds = new List<string> { adminId };

                for (int i = 1; i <= 10; i++)
                {
                    string email = $"tester{i}@biblioteka.pl";
                    var user = await userManager.FindByEmailAsync(email);
                    if (user == null)
                    {
                        user = new ApplicationUser { UserName = email, Email = email, Pseudonim = $"Gracz_{i}", EmailConfirmed = true };
                        await userManager.CreateAsync(user, "TestoweHaslo123!");
                    }
                    aktywniUzytkownicyIds.Add(user.Id);
                }

                var wszystkieGry = await context.ZasobyCyfrowe.ToListAsync();
                var random = new Random();
                var ocenyDoDodania = new List<Ocena>();

                foreach (var gra in wszystkieGry)
                {
                    int iloscGlosow = random.Next(3, aktywniUzytkownicyIds.Count + 1);
                    var losowiTesterzy = aktywniUzytkownicyIds.OrderBy(x => random.Next()).Take(iloscGlosow).ToList();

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
        }
    }
}