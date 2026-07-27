using Microsoft.AspNetCore.Identity;

namespace Inzynierka.Models
{
    public class ZgloszenieNaduzycia
    {
        public int Id { get; set; }
        public string Powod { get; set; }
        public bool CzyRozpatrzone { get; set; } = false;

        // Klucze obce
        public int ZasobCyfrowyId { get; set; }
        public ZasobCyfrowy ZasobCyfrowy { get; set; }
        public string UzytkownikId { get; set; }
        public ApplicationUser Uzytkownik { get; set; }
    }
}
