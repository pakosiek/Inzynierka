using Inzynierka.Data;
using Inzynierka.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace Inzynierka.Services
{
    public sealed class IndeksWyszukiwaniaPostaci
    {
        private const string KluczZasobow = "wyszukiwanie:zatwierdzone-zasoby";
        private const string KluczPostaci = "wyszukiwanie:zatwierdzone-postacie";
        private static readonly TimeSpan CzasWaznosci = TimeSpan.FromSeconds(30);

        private readonly ApplicationDbContext _context;
        private readonly IMemoryCache _cache;

        public IndeksWyszukiwaniaPostaci(ApplicationDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }

        public async Task<IReadOnlyList<ZasobWyszukiwania>> PobierzZasobyAsync()
        {
            return await _cache.GetOrCreateAsync<IReadOnlyList<ZasobWyszukiwania>>(KluczZasobow, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CzasWaznosci;
                return await _context.ZasobyCyfrowe
                    .AsNoTracking()
                    .Where(z => z.Status == StatusZasobu.Zatwierdzony)
                    .Select(z => new ZasobWyszukiwania(
                        z.Id,
                        z.Tytul,
                        z.Kategoria.Nazwa,
                        z.Oceny.Count(o => o.Wartosc > 0)))
                    .ToListAsync();
            }) ?? Array.Empty<ZasobWyszukiwania>();
        }

        public async Task<IReadOnlyList<PostacWyszukiwania>> PobierzPostacieAsync()
        {
            return await _cache.GetOrCreateAsync<IReadOnlyList<PostacWyszukiwania>>(KluczPostaci, async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = CzasWaznosci;

                var postacie = await _context.Postacie
                    .AsNoTracking()
                    .Where(p => p.Status == StatusZasobu.Zatwierdzony)
                    .Select(p => new PostacWyszukiwania
                    {
                        Id = p.Id,
                        Nazwa = p.ImieINazwisko,
                        SciezkaZdjecia = p.SciezkaZdjecia,
                        LiczbaUlubionych = p.UlubionePostacie.Count()
                    })
                    .ToListAsync();

                if (postacie.Count == 0)
                    return postacie;

                var postacIds = postacie.Select(p => p.Id).ToArray();
                var przypisania = await _context.PostacieZasobow
                    .AsNoTracking()
                    .Where(pz => postacIds.Contains(pz.PostacId) &&
                        pz.StatusPrzypisania == StatusZasobu.Zatwierdzony &&
                        pz.ZasobCyfrowy.Status == StatusZasobu.Zatwierdzony)
                    .Select(pz => new
                    {
                        pz.PostacId,
                        pz.ZasobCyfrowy.Tytul,
                        Kategoria = pz.ZasobCyfrowy.Kategoria.Nazwa
                    })
                    .ToListAsync();

                var przypisaniaPoPostaci = przypisania
                    .GroupBy(pz => pz.PostacId)
                    .ToDictionary(g => g.Key, g => g.Select(pz => new ZasobWyszukiwania(0, pz.Tytul, pz.Kategoria)).ToList());

                foreach (var postac in postacie)
                {
                    if (przypisaniaPoPostaci.TryGetValue(postac.Id, out var zasoby))
                        postac.Zasoby = zasoby;
                }

                return postacie;
            }) ?? Array.Empty<PostacWyszukiwania>();
        }

        public void UniewaznijPostacie()
        {
            _cache.Remove(KluczPostaci);
        }

        public void UniewaznijZasoby()
        {
            _cache.Remove(KluczZasobow);
        }
    }

    public sealed record ZasobWyszukiwania(
        int Id,
        string Tytul,
        string Kategoria,
        int LiczbaOcen = 0);

    public sealed class PostacWyszukiwania
    {
        public int Id { get; set; }
        public string Nazwa { get; set; } = string.Empty;
        public string? SciezkaZdjecia { get; set; }
        public int LiczbaUlubionych { get; set; }
        public List<ZasobWyszukiwania> Zasoby { get; set; } = new();
    }
}
