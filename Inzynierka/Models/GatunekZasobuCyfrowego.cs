namespace Inzynierka.Models
{
    public class GatunekZasobuCyfrowego
    {
        public int Id { get; set; }

        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; }

        public int GatunekId { get; set; }
        public Gatunek Gatunek { get; set; }
    }
}
