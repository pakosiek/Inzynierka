using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Inzynierka.Models
{
    // Enum do oznaczania, czy admin zatwierdził dodaną grę/film
    public enum StatusZasobu
    {
        Oczekujacy, // Użytkownik dodał, czeka na akceptację
        Zatwierdzony, // Widoczne na stronie
        Odrzucony // Admin odrzucił
    }
    public class ZasobCyfrowy
    {
        public int Id { get; set; }

        [Required]
        public string Tytul { get; set; }
        public string? TytulyAlternatywne { get; set; }
        public string Opis { get; set; }

        [Display(Name = "Okładka")]
        public string? SciezkaOkladki { get; set; }

        public StatusZasobu Status { get; set; } = StatusZasobu.Oczekujacy;

        // Klucze obce
        public int KategoriaId { get; set; }
        public Kategoria Kategoria { get; set; }

        public string UzytkownikId { get; set; } // ID usera, który to stworzył
        public ApplicationUser Uzytkownik { get; set; } // Jego Nazwa do Wyswietlania

        // Jeśli to jest np. DLC do gry, to tu będzie ID głównej gry
        public int? ZasobNadrzednyId { get; set; }
        public ZasobCyfrowy ZasobNadrzedny { get; set; }

        // Relacje 1 do wielu
        public ICollection<Ocena> Oceny { get; set; } = new List<Ocena>();
        public ICollection<Komentarz> Komentarze { get; set; } = new List<Komentarz>();
        public ICollection<Link> Linki { get; set; } = new List<Link>();
        public ICollection<SlowoKluczowe> SlowaKluczowe { get; set; } = new List<SlowoKluczowe>();
        public ICollection<ZgloszenieNaduzycia> ZgloszeniaNaduzycia { get; set; } = new List<ZgloszenieNaduzycia>();
        public ICollection<GatunekZasobuCyfrowego> GatunkiZasobu { get; set; } = new List<GatunekZasobuCyfrowego>();
        public ICollection<CechaKategoriiZasobuCyfrowego> CechyZasobu { get; set; } = new List<CechaKategoriiZasobuCyfrowego>();
        public virtual ICollection<PostacZasobu> PostaciZasobu { get; set; } = new List<PostacZasobu>();
    }
}
