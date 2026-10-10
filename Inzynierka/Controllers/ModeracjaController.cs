using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inzynierka.Data;
using Inzynierka.Models;

namespace Inzynierka.Controllers
{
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

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UkryjKomentarz(int id)
        {
            var zgloszenie = await _context.ZgloszeniaNaduzycia
                .Include(z => z.Komentarz)
                .FirstOrDefaultAsync(z => z.Id == id);

            if (zgloszenie?.Komentarz != null)
            {
                zgloszenie.Komentarz.CzyUkryty = true;
                zgloszenie.CzyRozpatrzone = true;
                await _context.SaveChangesAsync();
                TempData["KomunikatModeracji"] = "Komentarz został ukryty.";
            }
            return RedirectToAction(nameof(Zgloszenia));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ZablokujUzytkownika(int id)
        {
            var zgloszenie = await _context.ZgloszeniaNaduzycia
                .Include(z => z.Komentarz)
                    .ThenInclude(k => k!.Uzytkownik)
                .FirstOrDefaultAsync(z => z.Id == id);
            var uzytkownik = zgloszenie?.Komentarz?.Uzytkownik;

            if (zgloszenie == null || uzytkownik == null)
                return RedirectToAction(nameof(Zgloszenia));

            if (await _userManager.IsInRoleAsync(uzytkownik, "Admin"))
            {
                TempData["BladModeracji"] = "Nie można zablokować konta administratora.";
                return RedirectToAction(nameof(Zgloszenia));
            }

            uzytkownik.CzyZablokowany = true;
            zgloszenie.CzyRozpatrzone = true;
            await _context.SaveChangesAsync();
            TempData["KomunikatModeracji"] = $"Zablokowano konto {uzytkownik.Pseudonim}.";
            return RedirectToAction(nameof(Zgloszenia));
        }

        public async Task<IActionResult> ZablokowaniUzytkownicy()
        {
            var uzytkownicy = await _userManager.Users
                .Where(u => u.CzyZablokowany)
                .OrderBy(u => u.Pseudonim)
                .ToListAsync();
            return View(uzytkownicy);
        }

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