namespace Inzynierka.Models
{
    public class Link
    {
        // Reprezentuje zewnętrzne adresy URL powiązane z zasobem (np. oficjalna strona, zwiastun)
        public int Id { get; set; }
        public string Url { get; set; }
        public string Opis { get; set; }

        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; }
    }
}
