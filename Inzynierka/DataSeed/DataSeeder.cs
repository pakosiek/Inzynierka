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

            // --- FIX DLA POSTGRESQL: NAPRAWA LICZNIKÓW (SEKWENCJI) ---
            var maxGatunekId = await context.Gatunki.MaxAsync(g => (int?)g.Id) ?? 0;
            if (maxGatunekId > 0)
            {
                await context.Database.ExecuteSqlRawAsync($"SELECT setval('\"Gatunki_Id_seq\"', {maxGatunekId});");
            }

            var maxCechaId = await context.CechyKategorii.MaxAsync(c => (int?)c.Id) ?? 0;
            if (maxCechaId > 0)
            {
                await context.Database.ExecuteSqlRawAsync($"SELECT setval('\"CechyKategorii_Id_seq\"', {maxCechaId});");
            }
            // ---------------------------------------------------------

            var kategoriaGra = await context.Kategorie
                .FirstOrDefaultAsync(k => k.Nazwa.ToUpper() == "GRA");

            if (kategoriaGra == null)
            {
                kategoriaGra = new Kategoria { Nazwa = "GRA" };
                context.Kategorie.Add(kategoriaGra);
                await context.SaveChangesAsync();

                var maxKategoriaId = await context.Kategorie.MaxAsync(k => (int?)k.KategoriaId) ?? 0;
                if (maxKategoriaId > 0)
                {
                    await context.Database.ExecuteSqlRawAsync($"SELECT setval('\"Kategorie_KategoriaId_seq\"', {maxKategoriaId});");
                }
            }

            bool czyDodanoCos = false;


            // 2. SEEDOWANIE CECH (Z uwzględnieniem opcji wyboru)
            var cechyDoDodania = new List<CechaKategorii>
            {
                new CechaKategorii { Nazwa = "Platforma", DozwoloneWartosci = "PC,PS4,PS5,XBOX ONE,XBOX Series X/S,Nintendo Switch,Mobile", KategoriaId = kategoriaGra.KategoriaId },
                new CechaKategorii { Nazwa = "Deweloper", DozwoloneWartosci = null, KategoriaId = kategoriaGra.KategoriaId },
                new CechaKategorii { Nazwa = "Wydawca", DozwoloneWartosci = null, KategoriaId = kategoriaGra.KategoriaId },
                new CechaKategorii { Nazwa = "Data premiery", DozwoloneWartosci = null, KategoriaId = kategoriaGra.KategoriaId },
                new CechaKategorii { Nazwa = "Tryb gry", DozwoloneWartosci = "SinglePlayer,MultiPlayer,Co-Op,MMO", KategoriaId = kategoriaGra.KategoriaId },
                new CechaKategorii { Nazwa = "Klasyfikacja wiekowa", DozwoloneWartosci = "PEGI 3,PEGI 7,PEGI 12,PEGI 16,PEGI 18", KategoriaId = kategoriaGra.KategoriaId },
                new CechaKategorii { Nazwa = "Polska wersja językowa", DozwoloneWartosci = "Brak,Tylko Napisy,Pełny Dubbing", KategoriaId = kategoriaGra.KategoriaId },
                new CechaKategorii { Nazwa = "Model biznesowy", DozwoloneWartosci = "Kup by zagrać (B2P),Free to Play (F2P),Abonament", KategoriaId = kategoriaGra.KategoriaId },
                new CechaKategorii { Nazwa = "Silnik gry", DozwoloneWartosci = null, KategoriaId = kategoriaGra.KategoriaId }
            };

            foreach (var cecha in cechyDoDodania)
            {
                if (!await context.CechyKategorii.AnyAsync(c => c.Nazwa == cecha.Nazwa && c.KategoriaId == kategoriaGra.KategoriaId))
                {
                    context.CechyKategorii.Add(cecha);
                    czyDodanoCos = true;
                }
            }

            if (czyDodanoCos)
            {
                await context.SaveChangesAsync();
            }
        }
    }
}