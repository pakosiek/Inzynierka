using Inzynierka.Models;

namespace Inzynierka.ViewModels
{
    public class WyszukiwarkaViewModel
    {
        public string Kategoria { get; set; }

        // Główne pola wyszukiwania
        public string SzukanaFraza { get; set; }
        public List<int> WybraneGatunki { get; set; } = new List<int>();

        // Uniwersalne filtrowanie po cechach
        public string WybranaCechaNazwa { get; set; }
        public string WybranaCechaWartosc { get; set; }

        // DODANA BRAKUJĄCA WŁAŚCIWOŚĆ DLA KART WIDOKU:
        public string NazwaCechyTworcow { get; set; }

        // Słownik przechowujący nazwę sekcji (np. "Platforma") i listę wartości (np. "PC", "PS5")
        public Dictionary<string, List<string>> DostepneCechy { get; set; } = new Dictionary<string, List<string>>();

        public List<Gatunek> DostepneGatunki { get; set; } = new List<Gatunek>();
        public List<ZasobRankingViewModel> Wyniki { get; set; } = new List<ZasobRankingViewModel>();

        public bool CzyWyszukiwano { get; set; }
    }
}