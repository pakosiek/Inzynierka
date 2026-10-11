using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Inzynierka.Data;
using Inzynierka.Models;

namespace Inzynierka.Controllers
{
    // Zabezpieczenie: Tylko administrator ma dostęp do słowników
    [Authorize(Roles = "Admin")]
    public class GatunekController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GatunekController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Pobiera listę gatunków wraz ze skojarzonymi kategoriami
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Gatunki.Include(g => g.Kategoria);
            return View(await applicationDbContext.ToListAsync());
        }

        // Wyświetla formularz dodawania nowego gatunku
        public IActionResult Create()
        {
            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa");
            return View();
        }

        // Zapisuje nowy gatunek w bazie
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Gatunek gatunek)
        {
            // Wykluczamy właściwości nawigacyjne z walidacji, ponieważ z formularza 
            // przychodzi tylko relacyjny klucz obcy (KategoriaId), a nie cały obiekt.
            ModelState.Remove("Kategoria");
            ModelState.Remove("GatunkiZasobow");

            if (ModelState.IsValid)
            {
                _context.Gatunki.Add(gatunek);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa", gatunek.KategoriaId);
            return View(gatunek);
        }

        // Pozwala zmienić nazwę gatunku lub jego przypisanie
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var gatunek = await _context.Gatunki.FindAsync(id);
            if (gatunek == null) return NotFound();

            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa", gatunek.KategoriaId);
            return View(gatunek);
        }

        // Zapisuje zmiany edycji w bazie
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Gatunek gatunek)
        {
            if (id != gatunek.Id) return NotFound();

            ModelState.Remove("Kategoria");
            ModelState.Remove("GatunkiZasobow");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gatunek);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GatunekExists(gatunek.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa", gatunek.KategoriaId);
            return View(gatunek);
        }

        // Obsługa kasowania obiektu z bazy
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var gatunek = await _context.Gatunki
                .Include(g => g.Kategoria)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (gatunek == null) return NotFound();

            return View(gatunek);
        }

        // Fizyczne usunięcie rekordu z bazy
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gatunek = await _context.Gatunki.FindAsync(id);
            if (gatunek != null)
            {
                _context.Gatunki.Remove(gatunek);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Zabezpieczenie przed błędami współbieżności podczas edycji
        private bool GatunekExists(int id)
        {
            return _context.Gatunki.Any(e => e.Id == id);
        }
    }
}