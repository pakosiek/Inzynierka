using System.ComponentModel.DataAnnotations;

namespace Inzynierka.Models
{
    public class Postac
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Imię i/lub nazwisko postaci jest wymagane.")]
        [Display(Name = "Imię i Nazwisko")]
        public string ImieINazwisko { get; set; }

        public string? Opis { get; set; }

        [Display(Name = "Zdjęcie postaci")]
        public string? SciezkaZdjecia { get; set; }

        public string? IdZdjeciaZewnetrznego { get; set; }

        // Status weryfikacji postaci w systemie
        public StatusZasobu Status { get; set; } = StatusZasobu.Oczekujacy;

        // Relacja wiele-do-wielu: przypisania postaci do konkretnych zasobów
        public virtual ICollection<PostacZasobu> PostaciZasobow { get; set; } = new List<PostacZasobu>();

        // Relacja jeden-do-wielu: polubienia postaci przez użytkowników
        public virtual ICollection<UlubionaPostac> UlubionePostacie { get; set; } = new List<UlubionaPostac>();
    }
}
