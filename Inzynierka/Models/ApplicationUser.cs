using Microsoft.AspNetCore.Identity;

namespace Inzynierka.Models
{
    // Reprezentuje użytkownika aplikacji.
    // Rozszerza domyślną klasę IdentityUser (przechowującą m.in. adres e-mail i hash hasła) 
    // o niestandardowe dane profilowe: pseudonim oraz opcjonalną ścieżkę do awatara.
    public class ApplicationUser : IdentityUser
    {
        public string Pseudonim { get; set; } = null!;
        public string? SciezkaAwatara { get; set; }
        public string? IdAwataraZewnetrznego { get; set; }
        public bool CzyZablokowany { get; set; }
    }
}
