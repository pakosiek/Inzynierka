using System;
using System.ComponentModel.DataAnnotations;

namespace Inzynierka.Models
{
    public class EdycjaZasobu
    {
        public int Id { get; set; }

        // Relacja do oryginalnego zasobu (tego, który aktualizujemy)
        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; }

        // Relacja do użytkownika, który zaproponował zmianę
        public string UzytkownikId { get; set; }
        public ApplicationUser Uzytkownik { get; set; }

        // Pola z propozycjami (puste, jeśli użytkownik edytuje tylko inną sekcję)
        [Display(Name = "Proponowany opis")]
        public string? ProponowanyOpis { get; set; }

        // Przechowujemy zaznaczone przez użytkownika postaci jako tekst (np. "3,7,12")
        [Display(Name = "Proponowane postaci (ID)")]
        public string? ProponowanePostacieIds { get; set; }
        public string? ProponowaneCechyJson { get; set; }

        public string? ProponowanyTytul { get; set; }
        public string? ProponowaneTytulyAlternatywne { get; set; }
        public string? ProponowanaSciezkaOkladki { get; set; }
        public string? ProponowaneGatunkiIds { get; set; } // Ułatwienie: zapisywane po przecinku, np. "1,3,5"

        // Status edycji (domyślnie leci do weryfikacji)
        public StatusZasobu Status { get; set; } = StatusZasobu.Oczekujacy;

        [Display(Name = "Powód odrzucenia")]
        public string? PowodOdrzucenia { get; set; }

        public DateTime DataZgloszenia { get; set; } = DateTime.Now;
    }
}