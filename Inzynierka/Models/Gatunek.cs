namespace Inzynierka.Models
{
        public class Gatunek
        {
            public int Id { get; set; }
            public string Nazwa { get; set; }

            // Klucze Obce
            public int KategoriaId { get; set; }
            public Kategoria Kategoria { get; set; }

            public ICollection<GatunekZasobuCyfrowego> GatunkiZasobow { get; set; } = new List<GatunekZasobuCyfrowego>();
        }
}
