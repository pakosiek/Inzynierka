namespace Inzynierka.Models
{
    public class EdycjaPostaci
    {
        public int Id { get; set; }

        // Referencja do oryginalnego obiektu bazy danych
        public int PostacId { get; set; }
        public Postac Postac { get; set; }

        // Użytkownik proponujący poprawki
        public string? UzytkownikId { get; set; }
        public ApplicationUser Uzytkownik { get; set; }

        // Status rozpatrzenia zgłoszenia przez administratora
        public StatusZasobu Status { get; set; } = StatusZasobu.Oczekujacy;
        public DateTime DataZgloszenia { get; set; } = DateTime.UtcNow;

        // Bufor zmian - wartości null oznaczają brak modyfikacji danego pola
        public string? ProponowaneImieINazwisko { get; set; }
        public string? ProponowanyOpis { get; set; }
        public string? ProponowanaSciezkaZdjecia { get; set; }

        // Stan postaci z chwili zgłoszenia służy do wykrywania konfliktów z innymi propozycjami.
        public string? BazoweImieINazwisko { get; set; }
        public string? BazowyOpis { get; set; }
        public string? BazowaSciezkaZdjecia { get; set; }
    }
}
