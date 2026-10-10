namespace Inzynierka.Models
{
    public class Komentarz
    {
        public int Id { get; set; }
        public string Tresc { get; set; } = null!;
        public bool CzyUkryty { get; set; }

        // Automatyczne przypisanie czasu serwera przy tworzeniu instancji
        public DateTime DataDodania { get; set; } = DateTime.Now;

        // Relacja z zasobem, którego dotyczy komentarz
        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; } = null!;

        // Relacja z autorem wpisu
        public string UzytkownikId { get; set; } = null!;
        public ApplicationUser Uzytkownik { get; set; } = null!;

        // Relacja rekurencyjna - umożliwia tworzenie struktury drzewiastej (odpowiedzi na komentarze)
        public int? KomentarzNadrzednyId { get; set; }
        public Komentarz? KomentarzNadrzedny { get; set; }

        // Relacja z reakcjami na komentarz
        public ICollection<ReakcjaKomentarza> Reakcje { get; set; } = new List<ReakcjaKomentarza>();

        // Jeden komentarz może mieć wiele zgłoszeń
        public ICollection<ZgloszenieNaduzycia> ZgloszeniaNaduzycia { get; set; } = new List<ZgloszenieNaduzycia>();
    }
}
