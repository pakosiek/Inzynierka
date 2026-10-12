namespace Inzynierka.Models
{
    public class PostacZasobu
    {
        public int ZasobCyfrowyId { get; set; }
        public virtual ZasobCyfrowy ZasobCyfrowy { get; set; }

        public int PostacId { get; set; }
        public virtual Postac Postac { get; set; }

        // Rola postaci w danym zasobie (np. główna, poboczna, gościnna)
        public string Rola { get; set; }
        // Status przypisania. Domyślnie oczekujący na zaakceptowanie przez administratora systemu.
        public StatusZasobu StatusPrzypisania { get; set; } = StatusZasobu.Oczekujacy;

        // Zaznaczenie oznacza, że usunięcie zatwierdzonego przypisania czeka na decyzję administratora.
        public bool CzyOczekujeNaUsuniecie { get; set; }
    }
}
