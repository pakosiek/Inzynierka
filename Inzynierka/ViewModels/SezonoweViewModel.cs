using System.Collections.Generic;

namespace Inzynierka.ViewModels
{
    // Przekazuje widokowi sezonowe wyniki katalogu oraz dane potrzebne do nawigacji.
    public class SezonoweViewModel
    {
        // Kategoria prezentowanych zasobów.
        public string Kategoria { get; set; }

        // Sezon, którego dotyczą aktualnie wyświetlane wyniki.
        public string AktualnySezon { get; set; }

        // Najwcześniejszy rok premiery znaleziony w zatwierdzonych zasobach tej kategorii.
        public int NajwczesniejszyRok { get; set; }

        // Dostępne sezony, pomiędzy którymi może przełączać się użytkownik.
        public List<string> NawigacjaSezonow { get; set; } = new List<string>();

        // Ranking zasobów należących do wybranego sezonu.
        public List<ZasobRankingViewModel> Wyniki { get; set; } = new List<ZasobRankingViewModel>();

        // Nazwa cechy twórców właściwa dla wyświetlanej kategorii.
        public string NazwaCechyTworcow { get; set; }
    }
}
