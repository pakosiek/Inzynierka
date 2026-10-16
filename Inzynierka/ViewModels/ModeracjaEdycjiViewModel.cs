namespace Inzynierka.ViewModels
{
    // Łączy aktualne dane zasobu z propozycją użytkownika i decyzjami moderatora.
    public class ModeracjaEdycjiViewModel
    {
        // Identyfikatory propozycji edycji i edytowanego zasobu.
        public int EdycjaId { get; set; }
        public int ZasobCyfrowyId { get; set; }

        // Zapis stanu bazowego oraz proponowane identyfikatory gatunków i postaci.
        public string? StanBiezacyJson { get; set; }
        public string? ProponowaneGatunkiIds { get; set; }
        public string? ProponowanePostacieIds { get; set; }

        // Aktualny i zgłoszony opis zasobu.
        public string? AktualnyOpis { get; set; }
        public string? ProponowanyOpis { get; set; }

        // Proponowany tytuł, tytuły alternatywne, okładka i zasób nadrzędny.
        public string? ProponowanyTytul { get; set; }
        public string? ProponowaneTytulyAlternatywne { get; set; }
        public string? ProponowanaSciezkaOkladki { get; set; }
        public int? ProponowanyZasobNadrzednyId { get; set; }
        public bool CzyProponujeZasobNadrzedny { get; set; }
        public string? AktualnyZasobNadrzedny { get; set; }
        public string? ProponowanyZasobNadrzedny { get; set; }

        // Określają, które zmiany moderator chce zastosować.
        public bool ZastosujOpis { get; set; }
        public bool ZastosujPostacie { get; set; }
        public bool ZastosujCechy { get; set; }

        // Aktualne i proponowane wartości cech zasobu, indeksowane ich nazwami.
        public Dictionary<string, string> AktualneCechy { get; set; } = new();
        public Dictionary<string, string> ProponowaneCechy { get; set; } = new();

        // Pozostałe decyzje moderatora dotyczące pól zasobu.
        public bool ZastosujTytul { get; set; }
        public bool ZastosujOkladke { get; set; }
        public bool ZastosujGatunki { get; set; }
        public bool ZastosujZasobNadrzedny { get; set; }

        // Informują, czy pole zmieniło się w bazie od chwili zgłoszenia propozycji.
        public bool KonfliktTytulu { get; set; }
        public bool KonfliktOpisu { get; set; }
        public bool KonfliktOkladki { get; set; }
        public bool KonfliktGatunkow { get; set; }
        public bool KonfliktPostaci { get; set; }
        public bool KonfliktCech { get; set; }
        public bool KonfliktZasobuNadrzednego { get; set; }

        // Informuje, że nie udało się odtworzyć stanu bazowego propozycji.
        public bool CzyStanBazowyNieznany { get; set; }
    }
}
