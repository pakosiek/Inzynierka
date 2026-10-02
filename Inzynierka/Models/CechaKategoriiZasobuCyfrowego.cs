namespace Inzynierka.Models
{
    public class CechaKategoriiZasobuCyfrowego
    {
        public int Id { get; set; }

        // Identyfikator definicji cechy (np. "Klasyfikacja wiekowa").
        public int CechaKategoriiId { get; set; }
        public CechaKategorii CechaKategorii { get; set; }

        // Identyfikator konkretnego zasobu w katalogu (np. gra "GTA V").
        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; }

        // Właściwa wartość cechy dla zdefiniowanego zasobu (np. "PEGI 18").
        public string Wartosc { get; set; }
    }
}
