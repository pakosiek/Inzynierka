using System;
using System.ComponentModel.DataAnnotations;

namespace Inzynierka.Models
{
    public class EdycjaPostaci
    {
        public int Id { get; set; }

        public int PostacId { get; set; }
        public Postac Postac { get; set; }

        public string? UzytkownikId { get; set; }
        public ApplicationUser Uzytkownik { get; set; }

        public StatusZasobu Status { get; set; } = StatusZasobu.Oczekujacy;
        public DateTime DataZgloszenia { get; set; } = DateTime.UtcNow;

        // Proponowane zmiany
        public string? ProponowaneImieINazwisko { get; set; }
        public string? ProponowanyOpis { get; set; }
        public string? ProponowanaSciezkaZdjecia { get; set; }
    }
}