using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inzynierka.Data;
using Inzynierka.Models;

namespace Inzynierka.Controllers
{
    // Udostępnia administratorom funkcje obsługi zgłoszeń oraz zarządzania blokadami kont.
    [Authorize(Roles = "Admin")]
    public class ModeracjaController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ModeracjaController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }
        // Przygotowuje kolejkę nierozpatrzonych zgłoszeń wraz z danymi potrzebnymi do ich oceny.
        public async Task<IActionResult> Zgloszenia()
        {
            var zgloszenia = await _context.ZgloszeniaNaduzycia
                .Include(z => z.Uzytkownik)
                .Include(z => z.ZasobCyfrowy)
                .Include(z => z.Komentarz)
                    .ThenInclude(k => k!.Uzytkownik)
                .Where(z => !z.CzyRozpatrzone)
                .OrderBy(z => z.Id)
                .ToListAsync();

            var administratorzy = await _userManager.GetUsersInRoleAsync("Admin");
            ViewBag.KontaAdministratorow = administratorzy.Select(u => u.Id).ToHashSet();
            return View(zgloszenia);
        }
        // Zamyka zgłoszenie bez zmieniania treści komentarza ani danych zasobu.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OdrzucZgloszenie(int id)
        {
            var zgloszenie = await _context.ZgloszeniaNaduzycia.FindAsync(id);
            if (zgloszenie == null)
            {
                TempData["BladModeracji"] = "Nie znaleziono zgłoszenia.";
                return RedirectToAction(nameof(Zgloszenia));
            }

            if (zgloszenie.CzyRozpatrzone)
            {
                TempData["BladModeracji"] = "To zgłoszenie zostało już rozpatrzone.";
                return RedirectToAction(nameof(Zgloszenia));
            }

            zgloszenie.CzyRozpatrzone = true;
            await _context.SaveChangesAsync();
            TempData["KomunikatModeracji"] = "Zgłoszenie zostało odrzucone.";
            return RedirectToAction(nameof(Zgloszenia));
        }
        // Ukrywa komentarz, zachowując go w bazie, i zamyka pozostałe zgłoszenia dotyczące tej samej treści.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UkryjKomentarz(int id)
        {
            var zgloszenie = await _context.ZgloszeniaNaduzycia
                .Include(z => z.Komentarz)
                .FirstOrDefaultAsync(z => z.Id == id);
            if (zgloszenie == null)
            {
                TempData["BladModeracji"] = "Nie znaleziono zgłoszenia.";
                return RedirectToAction(nameof(Zgloszenia));
            }

            if (zgloszenie.CzyRozpatrzone)
            {
                TempData["BladModeracji"] = "To zgłoszenie zostało już rozpatrzone.";
                return RedirectToAction(nameof(Zgloszenia));
            }

            if (zgloszenie.Komentarz == null)
            {
                TempData["BladModeracji"] = "Nie znaleziono komentarza powiązanego ze zgłoszeniem.";
                return RedirectToAction(nameof(Zgloszenia));
            }
            var komentarz = zgloszenie.Komentarz;
            komentarz.CzyUkryty = true;

            var otwarteZgloszenia = await _context.ZgloszeniaNaduzycia
                .Where(z => z.KomentarzId == komentarz.Id && !z.CzyRozpatrzone)
                .ToListAsync();

            foreach (var powiazaneZgloszenie in otwarteZgloszenia)
            {
                powiazaneZgloszenie.CzyRozpatrzone = true;
            }

            await _context.SaveChangesAsync();
            TempData["KomunikatModeracji"] = "Komentarz ukryto i zamknięto jego pozostałe zgłoszenia.";
            return RedirectToAction(nameof(Zgloszenia));
        }
        // Blokuje autora komentarza i rozpatruje pozostałe zgłoszenia dotyczące tego komentarza.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ZablokujUzytkownika(int id)
        {
            var zgloszenie = await _context.ZgloszeniaNaduzycia
                .Include(z => z.Komentarz)
                    .ThenInclude(k => k!.Uzytkownik)
                .FirstOrDefaultAsync(z => z.Id == id);

            if (zgloszenie == null)
            {
                TempData["BladModeracji"] = "Nie znaleziono zgłoszenia.";
                return RedirectToAction(nameof(Zgloszenia));
            }

            if (zgloszenie.CzyRozpatrzone)
            {
                TempData["BladModeracji"] = "To zgłoszenie zostało już rozpatrzone.";
                return RedirectToAction(nameof(Zgloszenia));
            }

            var uzytkownik = zgloszenie.Komentarz.Uzytkownik;

            if (zgloszenie.Komentarz == null || uzytkownik == null)
            {
                TempData["BladModeracji"] = "Nie znaleziono autora komentarza powiązanego ze zgłoszeniem.";
                return RedirectToAction(nameof(Zgloszenia));
            }

            if (await _userManager.IsInRoleAsync(uzytkownik, "Admin"))
            {
                TempData["BladModeracji"] = "Nie można zablokować konta administratora.";
                return RedirectToAction(nameof(Zgloszenia));
            }

            if (uzytkownik.CzyZablokowany)
            {
                TempData["BladModeracji"] = "To konto jest już zablokowane.";
                return RedirectToAction(nameof(Zgloszenia));
            }

            uzytkownik.CzyZablokowany = true;
            var otwarteZgloszenia = await _context.ZgloszeniaNaduzycia
                .Where(z => z.KomentarzId == zgloszenie.Komentarz.Id && !z.CzyRozpatrzone)
                .ToListAsync();

            foreach (var powiazaneZgloszenie in otwarteZgloszenia)
            {
                powiazaneZgloszenie.CzyRozpatrzone = true;
            }

            await _context.SaveChangesAsync();
            TempData["KomunikatModeracji"] = $"Zablokowano konto {uzytkownik.Pseudonim} i zamknięto zgłoszenia dotyczące komentarza.";
            return RedirectToAction(nameof(Zgloszenia));
        }
        // Wyświetla konta, dla których administrator wcześniej ustawił blokadę.
        public async Task<IActionResult> ZablokowaniUzytkownicy()
        {
            var uzytkownicy = await _userManager.Users
                .Where(u => u.CzyZablokowany)
                .OrderBy(u => u.Pseudonim)
                .ToListAsync();
            return View(uzytkownicy);
        }
        // Zdejmuje blokadę konta na ręczne żądanie administratora.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> OdblokujUzytkownika(string id)
        {
            var uzytkownik = await _userManager.FindByIdAsync(id);
            if (uzytkownik != null && uzytkownik.CzyZablokowany)
            {
                uzytkownik.CzyZablokowany = false;
                await _context.SaveChangesAsync();
                TempData["KomunikatModeracji"] = $"Odblokowano konto {uzytkownik.Pseudonim}.";
            }
            return RedirectToAction(nameof(ZablokowaniUzytkownicy));
        }
    }
}
