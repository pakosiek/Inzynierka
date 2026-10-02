namespace Inzynierka.Models
{
    // Słownik z podziałem tematycznym (np. RPG, Akcja) w obrębie danej kategorii
    public class Gatunek
    {
        public int Id { get; set; }
        public string Nazwa { get; set; }

        public int KategoriaId { get; set; }
        public Kategoria Kategoria { get; set; }

        public ICollection<GatunekZasobuCyfrowego> GatunkiZasobow { get; set; } = new List<GatunekZasobuCyfrowego>();
    }
}
