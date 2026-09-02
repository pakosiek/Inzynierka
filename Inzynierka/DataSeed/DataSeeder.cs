using Inzynierka.Data;
using Inzynierka.Models;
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

            // 1. KATEGORIA: TYLKO GRA
            if (!await context.Kategorie.AnyAsync(k => k.Nazwa.ToUpper() == "GRA"))
            {
                context.Kategorie.Add(new Kategoria { Nazwa = "GRA" });
                await context.SaveChangesAsync();
            }

            var kategoriaGraId = await context.Kategorie.Where(k => k.Nazwa == "GRA").Select(k => k.KategoriaId).FirstOrDefaultAsync();

            // 2. WSZYSTKIE MOŻLIWE GATUNKI GIER
            var gatunkiGry = new[]
            {
                "RPG", "MMORPG", "Action RPG", "JRPG", "Strategia turowa (TBS)", "Strategia czasu rzeczywistego (RTS)",
                "Symulacja", "Symulacja menedżerska", "Symulator sportowy", "Survival", "Survival Horror", "Horror",
                "Karciana / Deckbuilder", "Visual Novel", "Strzelanka (FPS)", "Strzelanka (TPS)", "Shooter Looter",
                "Action-Adventure", "Soulslike", "Roguelike", "Roguelite", "Hack and slash", "Bijatyka",
                "MOBA", "Tower Defense", "Metroidvania", "Platformówka 2D", "Platformówka 3D", "Wyścigi zręcznościowe",
                "Symulator wyścigowy", "Sportowa", "Puzzle / Logiczna", "Sandbox", "Battle Royale", "Auto Battler",
                "Gacha", "Party Game", "Rhythm / Muzyczna", "Zarządzanie miastem (City Builder)", "Monster Catcher", "Stealth"
            };

            foreach (var g in gatunkiGry)
            {
                if (!await context.Gatunki.AnyAsync(x => x.Nazwa == g && x.KategoriaId == kategoriaGraId))
                    context.Gatunki.Add(new Gatunek { Nazwa = g, KategoriaId = kategoriaGraId });
            }
            await context.SaveChangesAsync();

            // 3. POBRANIE ADMINA DO PRZYPISANIA AUTORSTWA
            var adminId = await context.Users.Where(u => u.Email == "damian.pakosinski@gmail.com").Select(u => u.Id).FirstOrDefaultAsync();
            if (string.IsNullOrEmpty(adminId)) return;

            // 4. GENEROWANIE GIER
            if (!await context.ZasobyCyfrowe.AnyAsync())
            {
                var gry = new List<ZasobCyfrowy>
                {
                    // Twoje pewniaki i klasyki
                    new ZasobCyfrowy { Tytul = "World of Warcraft", Opis = "Legendarny MMORPG. Idealny dla magów i mistweaverów.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Palworld", Opis = "Survival z łapaniem stworków (wersja 1.0 ze skalowaniem bossów).", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Football Manager 2026", Opis = "Poprowadź FC Barcelonę lub inny klub do ostatecznej chwały.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Soukoku no Arterial", Opis = "Rozbudowana karcianka połączona z japońską Visual Novel.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    
                    // RPG & Action-Adventure
                    new ZasobCyfrowy { Tytul = "Wiedźmin 3: Dziki Gon", Opis = "Geralt z Rivii szuka Dziecka Niespodzianki.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Cyberpunk 2077", Opis = "V walczy o przetrwanie w futurystycznym Night City.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Elden Ring", Opis = "Zostań Eldeńskim Władcą w Ziemiach Pomiędzy.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Red Dead Redemption 2", Opis = "Epoka Dzikiego Zachodu zmierza ku końcowi.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Grand Theft Auto V", Opis = "Trzech kryminalistów robi skoki w Los Santos.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "The Elder Scrolls V: Skyrim", Opis = "Smocze Dziecię powraca by uratować Tamriel.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Fallout: New Vegas", Opis = "Pustkowia Mojave po nuklearnej apokalipsie.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Baldur's Gate 3", Opis = "Epicka przygoda oparta na systemie D&D.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Dark Souls III", Opis = "Koniec epoki Ognia.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Bloodborne", Opis = "Łowy w koszmarnym mieście Yharnam.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Sekiro: Shadows Die Twice", Opis = "Jednoręki wilk szuka zemsty w feudalnej Japonii.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "God of War (2018)", Opis = "Kratos i Atreus wyruszają na najwyższą górę.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "God of War Ragnarök", Opis = "Nadejście nordyckiego końca świata.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Ghost of Tsushima", Opis = "Samuraj odrzuca kodeks by uratować wyspę.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Horizon Zero Dawn", Opis = "Aloy odkrywa tajemnice zmechanizowanego świata.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "The Last of Us Part I", Opis = "Joel i Ellie przemierzają zrujnowane USA.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "The Last of Us Part II", Opis = "Okrutna opowieść o cyklu zemsty.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Persona 5 Royal", Opis = "Złodzieje serc kradną złe żądze dorosłych.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Monster Hunter: World", Opis = "Wielkie polowania na bestie w Nowym Świecie.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Hogwarts Legacy", Opis = "Otwarty świat w uniwersum Harry'ego Pottera.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    
                    // Multiplayer, FPS & E-sport
                    new ZasobCyfrowy { Tytul = "Counter-Strike 2", Opis = "Kultowa strzelanka taktyczna w nowej odsłonie.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "League of Legends", Opis = "Największa gra MOBA na świecie.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Dota 2", Opis = "Skomplikowana i rozbudowana MOBA od Valve.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Valorant", Opis = "Taktyczny hero shooter od Riot Games.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Apex Legends", Opis = "Dynamiczny Battle Royale oparty na drużynach.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Fortnite", Opis = "Globalny fenomen z budowaniem i strzelaniem.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Overwatch 2", Opis = "Drużynowy shooter Blizzarda.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "EA SPORTS FC 24", Opis = "Najnowsza odsłona serii dawniej znanej jako FIFA.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Rocket League", Opis = "Piłka nożna, ale grana samochodami rakietowymi.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Destiny 2", Opis = "Shooter Looter MMO od Bungie.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Doom Eternal", Opis = "Rzeź demonów w najczystszej postaci.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Half-Life 2", Opis = "Prawdziwy kamień milowy w historii gier FPS.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    
                    // Indie, Platformówki & Roguelike
                    new ZasobCyfrowy { Tytul = "Minecraft", Opis = "Nieskończony świat z klocków.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Terraria", Opis = "Kopanie i walka z bossami w środowisku 2D.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Stardew Valley", Opis = "Zarządzanie odziedziczoną farmą i relacje z mieszkańcami.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Hollow Knight", Opis = "Arcydzieło gatunku Metroidvania.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Hades", Opis = "Ucieczka z mitycznych podziemi.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Dead Cells", Opis = "Dynamiczny mix roguelite i metroidvanii.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "The Binding of Isaac: Rebirth", Opis = "Kultowy roguelike o płaczącym dziecku.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Celeste", Opis = "Niezwykle trudna platformówka o walce z depresją.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Ori and the Will of the Wisps", Opis = "Przepiękna platformówka z magicznym lasem.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Slay the Spire", Opis = "Znakomity karciany Roguelike.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "RimWorld", Opis = "Generator historii i kolonii.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Factorio", Opis = "Fabryka musi rosnąć.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Subnautica", Opis = "Survival w oceanie obcej planety.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },

                    // Nintendo & Fighting Games
                    new ZasobCyfrowy { Tytul = "The Legend of Zelda: Breath of the Wild", Opis = "Rewolucja w gatunku otwartych światów.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Super Mario Odyssey", Opis = "Trójwymiarowe skakanie na najwyższym poziomie.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Mario Kart 8 Deluxe", Opis = "Najlepsze wyścigi gokartów.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Super Smash Bros. Ultimate", Opis = "Największy crossover w historii gier.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Tekken 8", Opis = "Kolejny Turniej Króla Żelaznej Pięści.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Street Fighter 6", Opis = "Nowa era wirtualnych bijatyk.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Mortal Kombat 1", Opis = "Nowy początek brutalnej serii.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },

                    // Horror & Fabularne
                    new ZasobCyfrowy { Tytul = "Resident Evil 4 (Remake)", Opis = "Leon Kennedy rusza na ratunek córce prezydenta.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Resident Evil Village", Opis = "Ethan Winters w wampirzej wiosce.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Dead Space (Remake)", Opis = "Klaustrofobiczny horror na statku USG Ishimura.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Silent Hill 2", Opis = "Psychologiczna podróż do zamglonego miasta.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Alan Wake 2", Opis = "Pisarz uwięziony w Mrocznym Miejscu.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Control", Opis = "Walka z siłami paranormalnymi w nowojorskim biurowcu.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Detroit: Become Human", Opis = "Wielowątkowa historia o androidach.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    
                    // Strategie & City Buildery
                    new ZasobCyfrowy { Tytul = "Civilization VI", Opis = "Poprowadź swoją cywilizację od epoki kamienia po erę informacji.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Crusader Kings III", Opis = "Zarządzanie średniowieczną dynastią i intrygami.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Stellaris", Opis = "Podbój kosmosu na wielką skalę.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Cities: Skylines", Opis = "Najlepszy współczesny symulator budowy miasta.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Age of Empires II: Definitive Edition", Opis = "Król RTS-ów w odświeżonej formie.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "The Sims 4", Opis = "Zarządzanie życiem wirtualnych ludzi.", Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId }
                };

                context.ZasobyCyfrowe.AddRange(gry);
                await context.SaveChangesAsync();

                // 5. DODATKI I DLC
                var zapisaneGry = await context.ZasobyCyfrowe.ToDictionaryAsync(z => z.Tytul, z => z.Id);

                var dlcList = new List<ZasobCyfrowy>
                {
                    new ZasobCyfrowy { Tytul = "Wiedźmin 3: Krew i Wino", Opis = "Genialne rozszerzenie wprowadzające baśniowe Toussaint.", ZasobNadrzednyId = zapisaneGry["Wiedźmin 3: Dziki Gon"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Wiedźmin 3: Serca z Kamienia", Opis = "Pakt z Panem Lusterko.", ZasobNadrzednyId = zapisaneGry["Wiedźmin 3: Dziki Gon"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "World of Warcraft: The War Within", Opis = "Początek trylogii Worldsoul Saga.", ZasobNadrzednyId = zapisaneGry["World of Warcraft"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "World of Warcraft: Dragonflight", Opis = "Powrót na Smocze Wyspy.", ZasobNadrzednyId = zapisaneGry["World of Warcraft"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "World of Warcraft: Wrath of the Lich King", Opis = "Walka z Arthasem w Northrend.", ZasobNadrzednyId = zapisaneGry["World of Warcraft"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Cyberpunk 2077: Phantom Liberty", Opis = "Szpiegowski thriller z Idrisem Elbą.", ZasobNadrzednyId = zapisaneGry["Cyberpunk 2077"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Elden Ring: Shadow of the Erdtree", Opis = "Podróż do Krainy Cienia za Miquellą.", ZasobNadrzednyId = zapisaneGry["Elden Ring"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "The Elder Scrolls V: Skyrim - Dawnguard", Opis = "Wojna wampirów i łowców.", ZasobNadrzednyId = zapisaneGry["The Elder Scrolls V: Skyrim"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Bloodborne: The Old Hunters", Opis = "Odkryj tajemnice pierwszych łowców.", ZasobNadrzednyId = zapisaneGry["Bloodborne"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Monster Hunter World: Iceborne", Opis = "Mroźne wyzwania w nowym regionie Hoarfrost Reach.", ZasobNadrzednyId = zapisaneGry["Monster Hunter: World"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Ghost of Tsushima: Iki Island", Opis = "Jin wyrusza na wyspę pełną szamanów.", ZasobNadrzednyId = zapisaneGry["Ghost of Tsushima"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Horizon Zero Dawn: The Frozen Wilds", Opis = "Nowe zmechanizowane bestie w śnieżnej krainie Banuków.", ZasobNadrzednyId = zapisaneGry["Horizon Zero Dawn"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Destiny 2: The Final Shape", Opis = "Zakończenie Sagi Światła i Ciemności.", ZasobNadrzednyId = zapisaneGry["Destiny 2"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "The Binding of Isaac: Repentance", Opis = "Ostateczne, ogromne rozszerzenie do kultowego roguelike'a.", ZasobNadrzednyId = zapisaneGry["The Binding of Isaac: Rebirth"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId },
                    new ZasobCyfrowy { Tytul = "Civilization VI: Gathering Storm", Opis = "Systemy pogodowe i zmiany klimatyczne.", ZasobNadrzednyId = zapisaneGry["Civilization VI"], Status = StatusZasobu.Zatwierdzony, KategoriaId = kategoriaGraId, UzytkownikId = adminId }
                };

                context.ZasobyCyfrowe.AddRange(dlcList);
                await context.SaveChangesAsync();

                // 6. NAPRAWA LICZNIKÓW POSTGRESQL
                var maxZasobId = await context.ZasobyCyfrowe.MaxAsync(z => (int?)z.Id) ?? 0;
                if (maxZasobId > 0)
                {
                    await context.Database.ExecuteSqlRawAsync($"SELECT setval('\"ZasobyCyfrowe_Id_seq\"', {maxZasobId});");
                }
            }
        }
    }
}