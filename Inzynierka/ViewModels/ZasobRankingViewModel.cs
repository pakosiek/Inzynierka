using Inzynierka.Models;

namespace Inzynierka.ViewModels
{
    // Przekazuje widokowi dane zasobu wraz z jego pozycją w rankingu.
    public class ZasobRankingViewModel
    {
        // Zasób wyświetlany na liście rankingowej.
        public ZasobCyfrowy Zasob { get; set; }

        // Średnia ocena obliczona na podstawie ocen użytkowników.
        public double SredniaOcena { get; set; }

        // Liczba ocen uwzględnionych przy obliczaniu rankingu.
        public int LiczbaGlosow { get; set; }
    }
}
