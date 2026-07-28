namespace Inzynierka.Models
{
    public class PostacZasobu
    {
        public int ZasobCyfrowyId { get; set; }
        public virtual ZasobCyfrowy ZasobCyfrowy { get; set; }

        public int PostacId { get; set; }
        public virtual Postac Postac { get; set; }

        // Przechowujemy informację o roli, np. "Main", "Supporting", "Guest"
        public string Rola { get; set; }
        public Inzynierka.Models.StatusZasobu StatusPrzypisania { get; set; } = Inzynierka.Models.StatusZasobu.Oczekujacy;
    }
}
