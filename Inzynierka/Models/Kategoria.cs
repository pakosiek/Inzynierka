namespace Inzynierka.Models
{
    public class Kategoria
    {
        public int KategoriaId { get; set; }
        public string Nazwa { get; set; }
        public ICollection<ZasobCyfrowy> ZasobyCyfrowe { get; set; } = new List<ZasobCyfrowy>();
    }
}
