using Microsoft.AspNetCore.Identity;

namespace Inzynierka.Services
{
    // Zwraca polskie komunikaty dla błędów zgłaszanych przez ASP.NET Identity.
    public class PolishIdentityErrorDescriber : IdentityErrorDescriber
    {
        // Opisuje nieokreślony błąd operacji Identity.
        public override IdentityError DefaultError() => new() { Code = nameof(DefaultError), Description = "Wystąpił nieznany błąd." };

        // Informuje, że dane konta zmieniły się równolegle podczas zapisu.
        public override IdentityError ConcurrencyFailure() => new() { Code = nameof(ConcurrencyFailure), Description = "Błąd współbieżności, obiekt został zmodyfikowany." };

        // Informuje o niezgodnym haśle.
        public override IdentityError PasswordMismatch() => new() { Code = nameof(PasswordMismatch), Description = "Nieprawidłowe hasło." };

        // Informuje o nieprawidłowym lub wygasłym tokenie Identity.
        public override IdentityError InvalidToken() => new() { Code = nameof(InvalidToken), Description = "Nieprawidłowy token." };

        // Informuje, że podany login jest już powiązany z innym kontem zewnętrznym.
        public override IdentityError LoginAlreadyAssociated() => new() { Code = nameof(LoginAlreadyAssociated), Description = "Konto z tym loginem jest już powiązane." };

        // Opisuje błąd walidacji nazwy użytkownika.
        public override IdentityError InvalidUserName(string? userName) => new() { Code = nameof(InvalidUserName), Description = $"Nazwa użytkownika '{userName}' jest nieprawidłowa, może zawierać tylko litery i cyfry." };

        // Opisuje błąd walidacji adresu e-mail.
        public override IdentityError InvalidEmail(string? email) => new() { Code = nameof(InvalidEmail), Description = $"Adres e-mail '{email}' jest nieprawidłowy." };

        // Informuje, że wskazana nazwa użytkownika jest już zajęta.
        public override IdentityError DuplicateUserName(string userName) => new() { Code = nameof(DuplicateUserName), Description = $"Nazwa użytkownika '{userName}' jest już zajęta." };

        // Informuje, że adres e-mail jest już używany przez inne konto.
        public override IdentityError DuplicateEmail(string email) => new() { Code = nameof(DuplicateEmail), Description = $"Adres e-mail '{email}' jest już używany." };

        // Informuje, że hasło nie zawiera wymaganej cyfry.
        public override IdentityError PasswordRequiresDigit() => new() { Code = nameof(PasswordRequiresDigit), Description = "Hasło musi zawierać co najmniej jedną cyfrę ('0'-'9')." };

        // Informuje, że hasło nie zawiera wymaganej małej litery.
        public override IdentityError PasswordRequiresLower() => new() { Code = nameof(PasswordRequiresLower), Description = "Hasło musi zawierać co najmniej jedną małą literę ('a'-'z')." };

        // Informuje, że hasło nie zawiera wymaganej wielkiej litery.
        public override IdentityError PasswordRequiresUpper() => new() { Code = nameof(PasswordRequiresUpper), Description = "Hasło musi zawierać co najmniej jedną wielką literę ('A'-'Z')." };

        // Informuje o wymaganej liczbie różnych znaków w haśle.
        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) => new() { Code = nameof(PasswordRequiresUniqueChars), Description = $"Hasło musi zawierać co najmniej {uniqueChars} unikalnych znaków." };

        // Informuje o minimalnej wymaganej długości hasła.
        public override IdentityError PasswordTooShort(int length) => new() { Code = nameof(PasswordTooShort), Description = $"Hasło musi mieć co najmniej {length} znaków." };

        // Informuje, że hasło nie zawiera wymaganego znaku specjalnego.
        public override IdentityError PasswordRequiresNonAlphanumeric() => new() { Code = nameof(PasswordRequiresNonAlphanumeric), Description = "Hasło musi zawierać co najmniej jeden znak specjalny (np. !, @, #, ?)." };
    }
}
