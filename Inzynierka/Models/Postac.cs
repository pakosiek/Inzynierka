using System.ComponentModel.DataAnnotations;

namespace Inzynierka.Models
{
    public class Postac
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Imię i Nazwisko")]
        public string ImieINazwisko { get; set; }

        public string? Opis { get; set; }

        [Display(Name = "Zdjęcie postaci")]
        public string? SciezkaZdjecia { get; set; }

        public StatusZasobu Status { get; set; } = StatusZasobu.Oczekujacy;

        // Relacja do tabeli łączącej z zasobami
        public virtual ICollection<PostacZasobu> PostaciZasobow { get; set; } = new List<PostacZasobu>();

        // DODAJ TĘ LINIJKĘ: Relacja do polubień użytkowników
        public virtual ICollection<UlubionaPostac> UlubionePostacie { get; set; } = new List<UlubionaPostac>();
    }
}