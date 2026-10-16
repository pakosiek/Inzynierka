namespace Inzynierka.ViewModels
{
    public class ModeracjaEdycjiViewModel
    {
        public int EdycjaId { get; set; }
        public int ZasobCyfrowyId { get; set; }
        public string? StanBiezacyJson { get; set; }
        public string? ProponowaneGatunkiIds { get; set; }
        public string? ProponowanePostacieIds { get; set; }

        public string? AktualnyOpis { get; set; }
        public string? ProponowanyOpis { get; set; }

        // --- NOWE POLA DLA ZMIAN ---
        public string? ProponowanyTytul { get; set; }
        public string? ProponowaneTytulyAlternatywne { get; set; }
        public string? ProponowanaSciezkaOkladki { get; set; }

        // --- CHECKBOXY DECYZYJNE ADMINA ---
        public bool ZastosujOpis { get; set; }
        public bool ZastosujPostacie { get; set; }
        // Checkbox dla admina
        public bool ZastosujCechy { get; set; }

        // Pojemniki do wyświetlenia w widoku: klucz to nazwa cechy (np. "Platforma"), wartość to np. "PC, PS4"
        public Dictionary<string, string> AktualneCechy { get; set; } = new();
        public Dictionary<string, string> ProponowaneCechy { get; set; } = new();

        // NOWE CHECKBOXY:
        public bool ZastosujTytul { get; set; }
        public bool ZastosujOkladke { get; set; }
        public bool ZastosujGatunki { get; set; }
    }
}
