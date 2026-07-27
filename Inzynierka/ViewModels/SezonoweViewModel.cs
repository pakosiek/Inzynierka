using System.Collections.Generic;

namespace Inzynierka.ViewModels
{
    public class SezonoweViewModel
    {
        public string Kategoria { get; set; }
        public string AktualnySezon { get; set; }
        public List<string> NawigacjaSezonow { get; set; } = new List<string>();
        public List<ZasobRankingViewModel> Wyniki { get; set; } = new List<ZasobRankingViewModel>();
        public string NazwaCechyTworcow { get; set; }
    }
}