namespace Inzynierka.Models
{
    public class ReakcjaKomentarza
    {
        public int Id { get; set; }
        public int KomentarzId { get; set; }
        public Komentarz Komentarz { get; set; } = null!;
        public string UzytkownikId { get; set; } = null!;
        public ApplicationUser Uzytkownik { get; set; } = null!;
        public bool CzyPozytywna { get; set; } // true = Like, false = Dislike
    }
}