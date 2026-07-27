using System.ComponentModel.DataAnnotations;

namespace Inzynierka.Models
{
    public class Ocena
    {
        public int Id { get; set; }

        [Range(1, 10)] // Oceny od 1 do 10 
        public int Wartosc { get; set; }
        public DateTime DataWystawienia { get; set; }
        public int Status { get; set; }

        // Klucze obce
        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; }

        public string UzytkownikId { get; set; }
        public ApplicationUser Uzytkownik { get; set; }

        // powiązanie z komentarzem
        public int? KomentarzId { get; set; }
        public Komentarz Komentarz { get; set; }
    }
}
