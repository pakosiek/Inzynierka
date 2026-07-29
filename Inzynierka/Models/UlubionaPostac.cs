using Microsoft.AspNetCore.Identity; // Upewnij się, że masz ten using, jeśli używasz Identity
using System.ComponentModel.DataAnnotations;

namespace Inzynierka.Models // Zmień na swój namespace, jeśli masz inny
{
    public class UlubionaPostac
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string UzytkownikId { get; set; }

        // Zmień 'IdentityUser' na 'ApplicationUser' (lub inną klasę usera), jeśli masz własną
        public virtual ApplicationUser Uzytkownik { get; set; }

        [Required]
        public int PostacId { get; set; }
        public virtual Postac Postac { get; set; }

        public DateTime DataDodania { get; set; } = DateTime.UtcNow;
    }
}