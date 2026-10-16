namespace Inzynierka.ViewModels;

// Przekazuje do profilu zagregowane statystyki listy użytkownika dla jednej kategorii.
public sealed class ProfilStatystykiKategoriiViewModel
{
    // Łączna liczba zasobów użytkownika w tej kategorii.
    public int LiczbaWszystkich { get; init; }

    // Liczba zasobów oznaczonych jako będące w trakcie.
    public int LiczbaWTrakcie { get; init; }

    // Liczba ukończonych zasobów.
    public int LiczbaUkonczonych { get; init; }

    // Liczba zasobów, których realizacja została wstrzymana.
    public int LiczbaWstrzymanych { get; init; }

    // Liczba zasobów porzuconych przez użytkownika.
    public int LiczbaPorzuconych { get; init; }

    // Liczba zasobów zaplanowanych do obejrzenia lub ogrania.
    public int LiczbaPlanowanych { get; init; }

    // Liczba zasobów, którym użytkownik wystawił ocenę.
    public int LiczbaOcenionych { get; init; }

    // Średnia z ocen wystawionych w tej kategorii.
    public double SredniaOcen { get; init; }
}
