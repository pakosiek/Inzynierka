namespace Inzynierka.Models
{
    public class CechaKategorii
    {
        public int Id { get; set; }
        public string Nazwa { get; set; }
        // Zbiór predefiniowanych, dozwolonych wartości oddzielonych przecinkiem (np. obsługiwane platformy).
        // Jeśli pole ma wartość null, cecha może przyjmować dowolną wartość tekstową.
        public string? DozwoloneWartosci { get; set; }

        // Relacja określająca, do jakiej głównej kategorii (np. gry, seriale) należy dana cecha.
        public int KategoriaId { get; set; }
        public Kategoria Kategoria { get; set; }

        // Kolekcja konkretnych wartości przypisanych do zasobów.
        public ICollection<CechaKategoriiZasobuCyfrowego> CechyZasobow { get; set; } = new List<CechaKategoriiZasobuCyfrowego>();
    }
}
