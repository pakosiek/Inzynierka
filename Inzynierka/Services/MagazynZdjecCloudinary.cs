using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace Inzynierka.Services;

// Obsługuje tymczasowe i opublikowane zdjęcia postaci, okładki oraz awatary w Cloudinary.
public sealed class MagazynZdjecCloudinary
{
    private const string PrefixOczekujacego = "oczekujace:";
    private readonly Lazy<Cloudinary> _klient;

    // Przygotowuje leniwie inicjalizowanego klienta na podstawie konfiguracji aplikacji.
    public MagazynZdjecCloudinary(IConfiguration konfiguracja)
    {
        _klient = new Lazy<Cloudinary>(() =>
        {
            var adres = konfiguracja["CLOUDINARY_URL"];
            if (string.IsNullOrWhiteSpace(adres))
                throw new InvalidOperationException("Brak konfiguracji magazynu zdjęć. Ustaw CLOUDINARY_URL w ustawieniach projektu.");

            return new Cloudinary(adres) { Api = { Secure = true } };
        });
    }

    // Zapisuje zdjęcie postaci jako plik prywatny i zwraca jego identyfikator z formatem.
    public async Task<string> ZapiszOczekujaceAsync(Stream plik, string nazwaPliku, string format)
    {
        var wynik = await _klient.Value.UploadAsync(new ImageUploadParams
        {
            File = new FileDescription(nazwaPliku, plik),
            PublicId = $"postacie/oczekujace/{Guid.NewGuid():N}",
            Type = "authenticated",
            Format = format.TrimStart('.')
        });

        if (wynik.Error != null || string.IsNullOrWhiteSpace(wynik.PublicId))
            throw new InvalidOperationException(wynik.Error?.Message ?? "Nie udało się przesłać zdjęcia.");

        return $"{PrefixOczekujacego}{wynik.PublicId}|{wynik.Format}";
    }

    // Zapisuje okładkę oczekującą na moderację jako plik prywatny.
    public async Task<string> ZapiszOczekujacaOkladkeAsync(Stream plik, string nazwaPliku, string format)
    {
        var wynik = await _klient.Value.UploadAsync(new ImageUploadParams
        {
            File = new FileDescription(nazwaPliku, plik),
            PublicId = $"zasoby/oczekujace/{Guid.NewGuid():N}",
            Type = "authenticated",
            Format = format.TrimStart('.')
        });

        if (wynik.Error != null || string.IsNullOrWhiteSpace(wynik.PublicId))
            throw new InvalidOperationException(wynik.Error?.Message ?? "Nie udało się przesłać okładki.");

        return $"{PrefixOczekujacego}{wynik.PublicId}|{wynik.Format}";
    }

    // Publikuje awatar użytkownika i zwraca adres URL oraz identyfikator Cloudinary.
    public async Task<(string Sciezka, string PublicId)> ZapiszAwatarAsync(Stream plik, string nazwaPliku, string format)
    {
        var wynik = await _klient.Value.UploadAsync(new ImageUploadParams
        {
            File = new FileDescription(nazwaPliku, plik),
            PublicId = $"uzytkownicy/awatary/{Guid.NewGuid():N}",
            Type = "upload",
            Format = format.TrimStart('.')
        });

        if (wynik.Error != null || string.IsNullOrWhiteSpace(wynik.PublicId))
            throw new InvalidOperationException(wynik.Error?.Message ?? "Nie udało się przesłać awatara.");

        var sciezka = _klient.Value.Api.UrlImgUp
            .Type("upload")
            .Format(wynik.Format)
            .BuildUrl(wynik.PublicId);

        return (sciezka, wynik.PublicId);
    }

    // Buduje podpisany adres URL podglądu zdjęcia oczekującego na moderację.
    public string? UtworzPodglad(string? zapis)
    {
        if (!OdczytajOczekujace(zapis, out var publicId, out var format))
            return null;

        return _klient.Value.Api.UrlImgUp
            .Type("authenticated")
            .Format(format)
            .Signed(true)
            .BuildUrl(publicId);
    }

    // Przenosi zaakceptowane zdjęcie postaci z zasobu prywatnego do publicznego.
    public async Task<(string Sciezka, string PublicId)> OpublikujAsync(string zapis)
    {
        if (!OdczytajOczekujace(zapis, out var publicId, out var format))
            throw new InvalidOperationException("Nieprawidłowy identyfikator oczekującego zdjęcia.");

        var wynik = await _klient.Value.RenameAsync(new RenameParams(publicId, $"postacie/zaakceptowane/{Guid.NewGuid():N}")
        {
            ResourceType = ResourceType.Image,
            Type = "authenticated",
            ToType = "upload"
        });

        if (wynik.Error != null || string.IsNullOrWhiteSpace(wynik.PublicId))
            throw new InvalidOperationException(wynik.Error?.Message ?? "Nie udało się opublikować zdjęcia.");

        var sciezka = _klient.Value.Api.UrlImgUp
            .Type("upload")
            .Format(format)
            .BuildUrl(wynik.PublicId);

        return (sciezka, wynik.PublicId);
    }

    // Przenosi zaakceptowaną okładkę z zasobu prywatnego do publicznego.
    public async Task<(string Sciezka, string PublicId)> OpublikujOkladkeAsync(string zapis)
    {
        if (!OdczytajOczekujace(zapis, out var publicId, out var format))
            throw new InvalidOperationException("Nieprawidłowy identyfikator oczekującej okładki.");

        var wynik = await _klient.Value.RenameAsync(new RenameParams(publicId, $"zasoby/zaakceptowane/{Guid.NewGuid():N}")
        {
            ResourceType = ResourceType.Image,
            Type = "authenticated",
            ToType = "upload"
        });

        if (wynik.Error != null || string.IsNullOrWhiteSpace(wynik.PublicId))
            throw new InvalidOperationException(wynik.Error?.Message ?? "Nie udało się opublikować okładki.");

        var sciezka = _klient.Value.Api.UrlImgUp
            .Type("upload")
            .Format(format)
            .BuildUrl(wynik.PublicId);

        return (sciezka, wynik.PublicId);
    }

    // Usuwa prywatny plik zgłoszenia, jeśli zapis zawiera prawidłowy identyfikator oczekującego obrazu.
    public async Task UsunOczekujaceAsync(string? zapis)
    {
        if (!OdczytajOczekujace(zapis, out var publicId, out _)) return;
        await UsunAsync(publicId, "authenticated");
    }

    // Usuwa opublikowany obraz wskazany identyfikatorem Cloudinary.
    public async Task UsunOpublikowaneAsync(string? publicId)
    {
        if (string.IsNullOrWhiteSpace(publicId)) return;
        await UsunAsync(publicId, "upload");
    }

    // Odczytuje identyfikator i format ze znacznika zapisanego dla prywatnego obrazu.
    private static bool OdczytajOczekujace(string? zapis, out string publicId, out string format)
    {
        publicId = string.Empty;
        format = string.Empty;
        if (zapis == null || !zapis.StartsWith(PrefixOczekujacego, StringComparison.Ordinal)) return false;

        var dane = zapis[PrefixOczekujacego.Length..].Split('|', 2);
        if (dane.Length != 2 || string.IsNullOrWhiteSpace(dane[0]) || string.IsNullOrWhiteSpace(dane[1])) return false;
        publicId = dane[0];
        format = dane[1];
        return true;
    }

    // Wykonuje usunięcie obrazu z Cloudinary dla wskazanego typu dostępu.
    private async Task UsunAsync(string publicId, string typ)
    {
        var wynik = await _klient.Value.DestroyAsync(new DeletionParams(publicId)
        {
            ResourceType = ResourceType.Image,
            Type = typ,
            Invalidate = true
        });

        if (wynik.Error != null)
            throw new InvalidOperationException(wynik.Error.Message);
    }
}
