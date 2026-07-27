namespace Inzynierka.Models
{
    public class SlowoKluczowe
    {
        public int Id { get; set; }
        public string Slowo { get; set; }

        // Klucz obcy
        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; }
    }
}
