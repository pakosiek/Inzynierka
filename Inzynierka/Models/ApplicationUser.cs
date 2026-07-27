using Microsoft.AspNetCore.Identity;

namespace Inzynierka.Models
{
    public class ApplicationUser : IdentityUser // Klasa po to żeby wyświetlać swój login a nie email
    {
        public string Pseudonim { get; set; }
        public string? SciezkaAwatara { get; set; }
    }
}
