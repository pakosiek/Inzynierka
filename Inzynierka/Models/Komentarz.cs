namespace Inzynierka.Models
{
    public class Komentarz
    {
        public int Id { get; set; }
        public string Tresc { get; set; }
        public DateTime DataDodania { get; set; } = DateTime.Now;

        // Klucze obce
        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; }

        public string UzytkownikId { get; set; }
        public ApplicationUser Uzytkownik { get; set; }

        // Odpowiedzi na komentarze
        public int? KomentarzNadrzednyId { get; set; }
        public Komentarz KomentarzNadrzedny { get; set; }
    }
}
