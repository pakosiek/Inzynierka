namespace Inzynierka.ViewModels;

public sealed class ProfilStatystykiKategoriiViewModel
{
    public int LiczbaWszystkich { get; init; }
    public int LiczbaWTrakcie { get; init; }
    public int LiczbaUkonczonych { get; init; }
    public int LiczbaWstrzymanych { get; init; }
    public int LiczbaPorzuconych { get; init; }
    public int LiczbaPlanowanych { get; init; }
    public int LiczbaOcenionych { get; init; }
    public double SredniaOcen { get; init; }
}
