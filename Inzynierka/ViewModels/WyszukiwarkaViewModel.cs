using Inzynierka.Models;

namespace Inzynierka.ViewModels
{
    // Przechowuje kryteria wyszukiwania, dostępne filtry i wyniki katalogu.
    public class WyszukiwarkaViewModel
    {
        // Kategoria zasobów wybrana do wyszukiwania.
        public string Kategoria { get; set; }

        // Fraza wpisana przez użytkownika oraz identyfikatory wybranych gatunków.
        public string SzukanaFraza { get; set; }
        public List<int> WybraneGatunki { get; set; } = new List<int>();

        // Nazwa i wartość cechy używanej jako dodatkowy filtr.
        public string WybranaCechaNazwa { get; set; }
        public string WybranaCechaWartosc { get; set; }

        // Nazwa cechy opisującej twórców, wyświetlana na kartach wyników.
        public string NazwaCechyTworcow { get; set; }

        // Opcje filtrów cech pogrupowane według ich nazw.
        public Dictionary<string, List<string>> DostepneCechy { get; set; } = new Dictionary<string, List<string>>();

        // Gatunki dostępne dla wybranej kategorii.
        public List<Gatunek> DostepneGatunki { get; set; } = new List<Gatunek>();

        // Zasoby dopasowane do podanych kryteriów.
        public List<ZasobRankingViewModel> Wyniki { get; set; } = new List<ZasobRankingViewModel>();

        // Określa, czy użytkownik wykonał już wyszukiwanie.
        public bool CzyWyszukiwano { get; set; }
    }
}
