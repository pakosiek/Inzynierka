namespace Inzynierka.ViewModels
{
    // Reprezentuje przypisanie postaci do zasobu oczekujące na decyzję moderatora.
    public class OczekujacePrzypisaniePostaciViewModel
    {
        // Identyfikator i tytuł zasobu, którego dotyczy przypisanie.
        public int ZasobId { get; set; }
        public string TytulZasobu { get; set; } = string.Empty;

        // Rola postaci w zasobie oraz informacja, czy zgłoszono usunięcie przypisania.
        public string Rola { get; set; } = string.Empty;
        public bool CzyUsuniecie { get; set; }
    }

    // Przekazuje do widoku moderacji propozycję edycji postaci i zmian jej przypisań.
    public class ModeracjaEdycjiPostaciViewModel
    {
        // Identyfikatory edycji oraz postaci, której dotyczy zgłoszenie.
        public int EdycjaId { get; set; }
        public int PostacId { get; set; }

        // Aktualna i proponowana nazwa postaci.
        public string? AktualneImieINazwisko { get; set; }
        public string? ProponowaneImieINazwisko { get; set; }

        // Aktualny i proponowany opis postaci.
        public string? AktualnyOpis { get; set; }
        public string? ProponowanyOpis { get; set; }

        // Aktualne i proponowane zdjęcie postaci.
        public string? AktualnaSciezkaZdjecia { get; set; }
        public string? ProponowanaSciezkaZdjecia { get; set; }

        // Stan zapisany przy zgłoszeniu oraz dane bazowe wykorzystywane do wykrywania konfliktów.
        public string? StanBiezacyImieINazwisko { get; set; }
        public string? StanBiezacyOpis { get; set; }
        public string? StanBiezacySciezkaZdjecia { get; set; }
        public string? BazoweImieINazwisko { get; set; }
        public string? BazowyOpis { get; set; }
        public string? BazowaSciezkaZdjecia { get; set; }
        // Informacje o dostępności stanu bazowego i wykrytych konfliktach pól.
        public bool CzyStanBazowyZnany { get; set; }
        public bool KonfliktNazwy { get; set; }
        public bool KonfliktOpisu { get; set; }
        public bool KonfliktZdjecia { get; set; }

        // Wybór danych postaci, które moderator chce zatwierdzić.
        public bool ZastosujImieINazwisko { get; set; }
        public bool ZastosujOpis { get; set; }
        public bool ZastosujZdjecie { get; set; }

        // Oczekujące przypisania oraz decyzje moderatora dla każdego z nich.
        public List<OczekujacePrzypisaniePostaciViewModel> OczekujacePrzypisania { get; set; } = new();
        public Dictionary<int, string> DecyzjePrzypisan { get; set; } = new();
    }
}
