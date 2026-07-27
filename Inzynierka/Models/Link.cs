namespace Inzynierka.Models
{
    public class Link
    {
        public int Id { get; set; }
        public string Url { get; set; }
        public string Opis { get; set; }

        // Klucz obcy do Zasobu Cyfrowego
        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; }
    }
}
