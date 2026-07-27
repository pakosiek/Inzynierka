namespace Inzynierka.Models
{
    public class CechaKategoriiZasobuCyfrowego
    {
        public int Id { get; set; }

        public int CechaKategoriiId { get; set; }
        public CechaKategorii CechaKategorii { get; set; }

        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; }

        public string Wartosc { get; set; }
    }
}
