namespace Inzynierka.Models
{
    // Słownik kategoryzujący cały katalog na główne gałęzie (np. Gry, Seriale)
    public class Kategoria
    {
        public int KategoriaId { get; set; }
        public string Nazwa { get; set; }
        public ICollection<ZasobCyfrowy> ZasobyCyfrowe { get; set; } = new List<ZasobCyfrowy>();
    }
}
