namespace Inzynierka.ViewModels
{
    public class ModeracjaEdycjiViewModel
    {
        public int EdycjaId { get; set; }
        public int ZasobCyfrowyId { get; set; }

        public string? AktualnyOpis { get; set; }
        public string? ProponowanyOpis { get; set; }

        // --- NOWE POLA DLA ZMIAN ---
        public string? ProponowanyTytul { get; set; }
        public string? ProponowaneTytulyAlternatywne { get; set; }
        public string? ProponowanaSciezkaOkladki { get; set; }

        // --- CHECKBOXY DECYZYJNE ADMINA ---
        public bool ZastosujOpis { get; set; }
        public bool ZastosujPostacie { get; set; }

        // NOWE CHECKBOXY:
        public bool ZastosujTytul { get; set; }
        public bool ZastosujOkladke { get; set; }
        public bool ZastosujGatunki { get; set; }
    }
}