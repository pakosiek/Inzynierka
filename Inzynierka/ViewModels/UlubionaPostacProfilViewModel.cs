using Inzynierka.Models;

namespace Inzynierka.ViewModels;

// Przechowuje ulubioną postać wraz z kategorią i konkretnym zasobem jej wersji.
public sealed record UlubionaPostacProfilViewModel(
    Postac Postac,
    string KategoriaNazwa,
    int? ZasobCyfrowyId,
    string? TytulZasobu);
