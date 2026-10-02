namespace Inzynierka.Models
{
    // Tagi ułatwiające wyszukiwanie i kategoryzację zasobu w katalogu
    public class SlowoKluczowe
    {
        public int Id { get; set; }
        public string Slowo { get; set; }

        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; }
    }
}
