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

            // Pobieramy Twoje obecne gry prosto z bazy
            var wszystkieGry = await context.ZasobyCyfrowe.ToListAsync();
            if (!wszystkieGry.Any()) return;

            // Jeśli tabela Oceny jest pusta, generujemy sztuczny ruch
            if (!await context.Oceny.AnyAsync())
            {
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
                var aktywniUzytkownicyIds = new List<string>();

                // 1. Dodajemy Twoje konto admina do puli oceniających (jeśli istnieje)
                var admin = await userManager.FindByEmailAsync("damian.pakosinski@gmail.com");
                if (admin != null)
                {
                    aktywniUzytkownicyIds.Add(admin.Id);
                }

                // 2. Tworzymy 10 wirtualnych testerów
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

                // 3. Generujemy losowe oceny dla TWOICH istniejących gier
                var random = new Random();
                var ocenyDoDodania = new List<Ocena>();

                foreach (var gra in wszystkieGry)
                {
                    // Losujemy, ile osób z naszej 11-osobowej puli oceni tę grę (od 3 do 11 osób)
                    int iloscGlosow = random.Next(3, aktywniUzytkownicyIds.Count + 1);
                    var losowiTesterzy = aktywniUzytkownicyIds.OrderBy(x => random.Next()).Take(iloscGlosow).ToList();

                    foreach (var uId in losowiTesterzy)
                    {
                        int ocena = random.Next(5, 11);
                        int status = random.Next(1, 6); // 1-W trakcie, 2-Ukończone, 3-Wstrzymane, 4-Porzucone, 5-Planowane

                        // Losowość: Gry "Planowane" lub "W trakcie" mogą nie mieć jeszcze wystawionej noty
                        if ((status == 5 || status == 1) && random.Next(0, 2) == 0)
                        {
                            ocena = 0;
                        }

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

                // 4. Naprawa licznika sekwencji w PostgreSQL po masowym dodaniu
                var maxOcenaId = await context.Oceny.MaxAsync(o => (int?)o.Id) ?? 0;
                if (maxOcenaId > 0)
                {
                    await context.Database.ExecuteSqlRawAsync($"SELECT setval('\"Oceny_Id_seq\"', {maxOcenaId});");
                }
            }
        }
    }
}