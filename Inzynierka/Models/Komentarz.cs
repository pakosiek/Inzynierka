namespace Inzynierka.Models
{
    public class Komentarz
    {
        public int Id { get; set; }
        public string Tresc { get; set; }

        // Automatyczne przypisanie czasu serwera przy tworzeniu instancji
        public DateTime DataDodania { get; set; } = DateTime.Now;

        // Relacja z zasobem, którego dotyczy komentarz
        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; }

        // Relacja z autorem wpisu
        public string UzytkownikId { get; set; }
        public ApplicationUser Uzytkownik { get; set; }

        // Relacja rekurencyjna - umożliwia tworzenie struktury drzewiastej (odpowiedzi na komentarze)
        public int? KomentarzNadrzednyId { get; set; }
        public Komentarz KomentarzNadrzedny { get; set; }
    }
}
