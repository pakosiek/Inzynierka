using System.ComponentModel.DataAnnotations;

namespace Inzynierka.Models
{
    public class UlubionaPostac
    {
        [Key]
        public int Id { get; set; }

        // Relacja z autorem polubienia
        [Required]
        public string UzytkownikId { get; set; }
        public virtual ApplicationUser Uzytkownik { get; set; }

        // Relacja z polubioną postacią
        [Required]
        public int PostacId { get; set; }
        public virtual Postac Postac { get; set; }

        // Wskazuje konkretną wersję postaci powiązaną z wybranym zasobem.
        public int? ZasobCyfrowyId { get; set; }
        public virtual PostacZasobu? PrzypisaniePostaci { get; set; }

        // Czas akcji zapisany w uniwersalnym standardzie UTC
        public DateTime DataDodania { get; set; } = DateTime.UtcNow;
    }
}
