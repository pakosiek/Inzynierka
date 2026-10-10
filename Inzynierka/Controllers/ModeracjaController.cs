using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inzynierka.Data;
using Inzynierka.Models;

namespace Inzynierka.Controllers
{
    // Dostęp tylko dla administratorów
    [Authorize(Roles = "Admin")]
    public class ModeracjaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ModeracjaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Moderacja/Zgloszenia
        public async Task<IActionResult> Zgloszenia()
        {
            // Pobieramy tylko nierozpatrzone zgłoszenia
            var zgloszenia = await _context.ZgloszeniaNaduzycia
                .Include(z => z.Uzytkownik) // Kto zgłosił
                .Include(z => z.ZasobCyfrowy) // Jakiej gry to dotyczy
                .Include(z => z.Komentarz)
                    .ThenInclude(k => k.Uzytkownik) // Kto napisał zgłoszony komentarz
                .Where(z => !z.CzyRozpatrzone)
                .OrderBy(z => z.Id)
                .ToListAsync();

            return View(zgloszenia);
        }

        // POST: Odrzucenie zgłoszenia (Fałszywy alarm)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OdrzucZgloszenie(int id)
        {
            var zgloszenie = await _context.ZgloszeniaNaduzycia.FindAsync(id);
            if (zgloszenie != null)
            {
                zgloszenie.CzyRozpatrzone = true;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Zgloszenia));
        }

        // POST: Usunięcie wulgarnego komentarza
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UsunKomentarz(int id)
        {
            var zgloszenie = await _context.ZgloszeniaNaduzycia
                .Include(z => z.Komentarz)
                .FirstOrDefaultAsync(z => z.Id == id);

            if (zgloszenie != null && zgloszenie.KomentarzId != null)
            {
                var komentarz = await _context.Komentarze.FindAsync(zgloszenie.KomentarzId);
                if (komentarz != null)
                {
                    // Soft Delete - chroni drzewo komentarzy przed zawaleniem się
                    komentarz.Tresc = "[Komentarz usunięty przez moderatora]";
                }

                zgloszenie.CzyRozpatrzone = true; // Zamykamy sprawę
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Zgloszenia));
        }
    }
}