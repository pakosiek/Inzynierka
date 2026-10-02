namespace Inzynierka.Models
{
    // Tabela asocjacyjna realizująca relację wiele-do-wielu między zasobem a gatunkiem
    public class GatunekZasobuCyfrowego
    {
        public int Id { get; set; }

        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; }

        public int GatunekId { get; set; }
        public Gatunek Gatunek { get; set; }
    }
}
