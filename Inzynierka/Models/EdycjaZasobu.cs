using System.ComponentModel.DataAnnotations;

namespace Inzynierka.Models
{
    public class EdycjaZasobu
    {
        public int Id { get; set; }

        // Referencja do oryginalnego zasobu poddawanego edycji
        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; }

        // Autor proponowanych zmian
        public string UzytkownikId { get; set; }
        public ApplicationUser Uzytkownik { get; set; }

        // Bufor zmian - wartości null oznaczają, że dane pole nie było modyfikowane przez użytkownika
        [Display(Name = "Proponowany opis")]
        public string? ProponowanyOpis { get; set; }

        // Zdenormalizowane listy identyfikatorów przechowywane jako tekst (np. "3,7,12")
        [Display(Name = "Proponowane postaci (ID)")]
        public string? ProponowanePostacieIds { get; set; }
        // Zserializowana struktura nowych cech
        public string? ProponowaneCechyJson { get; set; }
        public string? ProponowanyTytul { get; set; }
        public string? ProponowaneTytulyAlternatywne { get; set; }
        public string? ProponowanaSciezkaOkladki { get; set; }
        public string? ProponowaneGatunkiIds { get; set; }
        public int? ProponowanyZasobNadrzednyId { get; set; }
        public bool CzyProponujeZasobNadrzedny { get; set; }

        // Migawka danych zasobu przy zgłoszeniu pozwala wykryć nieaktualne propozycje.
        public string? BazowyStanJson { get; set; }

        // // Status weryfikacji zgłoszenia
        public StatusZasobu Status { get; set; } = StatusZasobu.Oczekujacy;

        [Display(Name = "Powód odrzucenia")]
        public string? PowodOdrzucenia { get; set; }

        public DateTime DataZgloszenia { get; set; } = DateTime.Now;
    }
}
