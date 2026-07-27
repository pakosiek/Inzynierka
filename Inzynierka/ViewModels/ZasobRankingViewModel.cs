using Inzynierka.Models;

namespace Inzynierka.ViewModels
{
    public class ZasobRankingViewModel
    {
        public ZasobCyfrowy Zasob { get; set; }
        public double SredniaOcena { get; set; }
        public int LiczbaGlosow { get; set; }
    }
}