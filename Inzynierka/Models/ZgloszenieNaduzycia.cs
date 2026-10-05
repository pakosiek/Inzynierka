namespace Inzynierka.Models
{
    public class ZgloszenieNaduzycia
    {
        // Encja obsługująca system raportowania błędów lub naruszeń regulaminu przez społeczność
        public int Id { get; set; }
        // Opcjonalne wyjaśnienie powodu zgłoszenia
        public string? Powod { get; set; }
        public bool CzyRozpatrzone { get; set; } = false;

        // W jakiej grze zostało stworzono głoszenie
        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; } = null!;

        // Do jakiego użytkownika sie odnosi
        public string UzytkownikId { get; set; } = null!;
        public ApplicationUser Uzytkownik { get; set; } = null!;

        // Do jakiego komentarza się odnosi
        public int? KomentarzId { get; set; }
        public Komentarz? Komentarz { get; set; }
    }
}
