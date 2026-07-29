namespace Inzynierka.ViewModels
{
    public class ModeracjaEdycjiPostaciViewModel
    {
        public int EdycjaId { get; set; }
        public int PostacId { get; set; }

        public string? AktualneImieINazwisko { get; set; }
        public string? ProponowaneImieINazwisko { get; set; }

        public string? AktualnyOpis { get; set; }
        public string? ProponowanyOpis { get; set; }

        public string? AktualnaSciezkaZdjecia { get; set; }
        public string? ProponowanaSciezkaZdjecia { get; set; }

        // Przełączniki
        public bool ZastosujImieINazwisko { get; set; }
        public bool ZastosujOpis { get; set; }
        public bool ZastosujZdjecie { get; set; }
    }
}