using Inzynierka.Data;
using Inzynierka.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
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

            // Upewniamy się, że baza danych istnieje
            await context.Database.EnsureCreatedAsync();

            // --- FIX DLA POSTGRESQL: NAPRAWA ZEPSUTEGO LICZNIKA (SEKWENCJI) ---
            var maxGatunekId = await context.Gatunki.MaxAsync(g => (int?)g.Id) ?? 0;
            if (maxGatunekId > 0)
            {
                // Synchronizujemy licznik PostgreSQL z najwyższym ID, aby uniknąć błędu 23505 (duplicate key)
                await context.Database.ExecuteSqlRawAsync($"SELECT setval('\"Gatunki_Id_seq\"', {maxGatunekId});");
            }
            // ------------------------------------------------------------------

            // Szukamy kategorii "GRA"
            var kategoriaGra = await context.Kategorie
                .FirstOrDefaultAsync(k => k.Nazwa.ToUpper() == "GRA");

            if (kategoriaGra == null)
            {
                kategoriaGra = new Kategoria { Nazwa = "GRA" };
                context.Kategorie.Add(kategoriaGra);
                await context.SaveChangesAsync();

                // Jeśli dodaliśmy kategorię, też dla pewności synchronizujemy jej licznik
                var maxKategoriaId = await context.Kategorie.MaxAsync(k => (int?)k.KategoriaId) ?? 0;
                if (maxKategoriaId > 0)
                {
                    await context.Database.ExecuteSqlRawAsync($"SELECT setval('\"Kategorie_KategoriaId_seq\"', {maxKategoriaId});");
                }
            }

            // Lista rozbudowanych gatunków do automatycznego wstrzyknięcia
            var gatunkiDoDodania = new[]
            {
                "MMORPG",
                "Survival",
                "Symulacja menedżerska",
                "Symulacja sportowa",
                "Karciana / Deckbuilder",
                "Visual Novel",
                "Monster Catcher",
                "Strzelanka (Shooter)",
                "Platformówka",
                "Przygodowa (Action-Adventure)",
                "Roguelike",
                "Soulslike",
                "Hack and slash",
                "Bijatyka",
                "MOBA",
                "Tower Defense",
                "Metroidvania"
            };

            bool czyDodanoCos = false;

            foreach (var nazwa in gatunkiDoDodania)
            {
                // Sprawdzamy, czy gatunek w tej kategorii już istnieje
                if (!await context.Gatunki.AnyAsync(g => g.Nazwa == nazwa && g.KategoriaId == kategoriaGra.KategoriaId))
                {
                    context.Gatunki.Add(new Gatunek
                    {
                        Nazwa = nazwa,
                        KategoriaId = kategoriaGra.KategoriaId
                    });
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