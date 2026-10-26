using Inzynierka.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Inzynierka.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Główne tabele
        public DbSet<ZasobCyfrowy> ZasobyCyfrowe { get; set; }
        public DbSet<Kategoria> Kategorie { get; set; }
        public DbSet<Ocena> Oceny { get; set; }
        public DbSet<Komentarz> Komentarze { get; set; }

        // Tabele dodatkowe i słownikowe
        public DbSet<Link> Linki { get; set; }
        public DbSet<SlowoKluczowe> SlowaKluczowe { get; set; }
        public DbSet<ZgloszenieNaduzycia> ZgloszeniaNaduzycia { get; set; }
        public DbSet<Gatunek> Gatunki { get; set; }
        public DbSet<CechaKategorii> CechyKategorii { get; set; }

        // Tabele łączące (wiele-do-wielu z dodatkowymi polami)
        public DbSet<GatunekZasobuCyfrowego> GatunkiZasobow { get; set; }
        public DbSet<CechaKategoriiZasobuCyfrowego> CechyZasobow { get; set; }
        public DbSet<Postac> Postacie { get; set; }
        public DbSet<PostacZasobu> PostacieZasobow { get; set; }

        public DbSet<EdycjaZasobu> EdycjeZasobow { get; set; }
        public DbSet<EdycjaPostaci> EdycjePostaci { get; set; }
        public DbSet<UlubionaPostac> UlubionePostacie { get; set; }
        public DbSet<ReakcjaKomentarza> ReakcjeKomentarzy { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 1. Relacje dla CechyZasobu
            builder.Entity<CechaKategoriiZasobuCyfrowego>()
                .HasOne(c => c.ZasobCyfrowy)
                .WithMany(z => z.CechyZasobu)
                .HasForeignKey(c => c.ZasobCyfrowyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CechaKategoriiZasobuCyfrowego>()
                .HasOne(c => c.CechaKategorii)
                .WithMany(ck => ck.CechyZasobow)
                .HasForeignKey(c => c.CechaKategoriiId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. Relacje dla GatunkiZasobow
            builder.Entity<GatunekZasobuCyfrowego>()
                .HasOne(g => g.ZasobCyfrowy)
                .WithMany(z => z.GatunkiZasobu)
                .HasForeignKey(g => g.ZasobCyfrowyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<GatunekZasobuCyfrowego>()
                .HasOne(g => g.Gatunek)
                .WithMany(gat => gat.GatunkiZasobow)
                .HasForeignKey(g => g.GatunekId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<ZasobCyfrowy>()
                .HasOne(z => z.Uzytkownik)
                .WithMany()
                .HasForeignKey(z => z.UzytkownikId)
                .OnDelete(DeleteBehavior.Restrict);

            // 1. Klucz główny to kombinacja obu ID
            builder.Entity<PostacZasobu>()
                .HasKey(pz => new { pz.ZasobCyfrowyId, pz.PostacId });

            // 2. Relacja: PostacZasobu -> ZasobCyfrowy
            builder.Entity<PostacZasobu>()
                .HasOne(pz => pz.ZasobCyfrowy)
                .WithMany(z => z.PostaciZasobu)
                .HasForeignKey(pz => pz.ZasobCyfrowyId);

            // 3. Relacja: PostacZasobu -> Postac
            builder.Entity<PostacZasobu>()
                .HasOne(pz => pz.Postac)
                .WithMany(p => p.PostaciZasobow)
                .HasForeignKey(pz => pz.PostacId);

            builder.Entity<UlubionaPostac>()
                .HasOne(u => u.PrzypisaniePostaci)
                .WithMany()
                .HasForeignKey(u => new { u.ZasobCyfrowyId, u.PostacId })
                .HasPrincipalKey(pz => new { pz.ZasobCyfrowyId, pz.PostacId })
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<UlubionaPostac>()
                .HasIndex(u => new { u.UzytkownikId, u.PostacId, u.ZasobCyfrowyId });
        }
    }

}
