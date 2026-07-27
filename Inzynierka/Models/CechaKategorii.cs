namespace Inzynierka.Models
{
    public class CechaKategorii
    {
        public int Id { get; set; }
        public string Nazwa { get; set; }
        //Po przecinku opcje, np. "PC, PS4, PS5, Xbox"
        public string? DozwoloneWartosci { get; set; }
        // Klucze Obce

        public int KategoriaId { get; set; }
        public Kategoria Kategoria { get; set; }

        public ICollection<CechaKategoriiZasobuCyfrowego> CechyZasobow { get; set; } = new List<CechaKategoriiZasobuCyfrowego>();
    }
}
