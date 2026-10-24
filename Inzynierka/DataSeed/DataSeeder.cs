using Inzynierka.Data;
using Inzynierka.Models;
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

            string[] nazwyKategorii = { "FILM", "SERIAL", "KSIAZKA" };
            (string Kategoria, string Nazwa)[] gatunki = { };
            (string Kategoria, string Nazwa, string? DozwoloneWartosci)[] cechy =
            {
                ("FILM", "Data premiery", null),
                ("FILM", "Reżyser", null),
                ("SERIAL", "Data premiery", null),
                ("SERIAL", "Twórca", null),
                ("KSIAZKA", "Data premiery", null),
                ("KSIAZKA", "Autor", null)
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
        }
    }
}
