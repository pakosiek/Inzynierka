using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Inzynierka.Data;
using Inzynierka.Models;

namespace Inzynierka.Controllers
{
    [Authorize(Roles = "Admin")]
    public class KategoriaController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KategoriaController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Wyświetla listę wszystkich głównych kategorii w systemie
        public async Task<IActionResult> Index()
        {
            return View(await _context.Kategorie.ToListAsync());
        }

        // Wyświetla formularz dodawania nowej kategorii
        public IActionResult Create()
        {
            return View();
        }

        // Zapisuje nową kategorię w bazie
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Kategoria kategoria)
        {
            // Ignorujemy właściwości nawigacyjne (listy powiązanych obiektów), 
            // ponieważ z formularza przychodzi tylko nazwa kategorii.
            ModelState.Remove("Gatunki");
            ModelState.Remove("CechyKategorii");
            ModelState.Remove("ZasobyCyfrowe");

            if (ModelState.IsValid)
            {
                _context.Add(kategoria);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(kategoria);
        }

        // Pozwala zmienić nazwę kategorii (widok formularza)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var kategoria = await _context.Kategorie.FindAsync(id);
            if (kategoria == null) return NotFound();

            return View(kategoria);
        }

        // Zapisuje zmiany nazwy kategorii w bazie
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Kategoria kategoria)
        {
            if (id != kategoria.KategoriaId) return NotFound();

            // Ignorujemy właściwości nawigacyjne
            ModelState.Remove("Gatunki");
            ModelState.Remove("CechyKategorii");
            ModelState.Remove("ZasobyCyfrowe");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(kategoria);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!KategoriaExists(kategoria.KategoriaId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(kategoria);
        }

        // Obsługa kasowania obiektu z bazy (ekran potwierdzenia)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var kategoria = await _context.Kategorie
                .FirstOrDefaultAsync(m => m.KategoriaId == id);

            if (kategoria == null) return NotFound();

            return View(kategoria);
        }

        // Fizyczne usunięcie rekordu z bazy
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var kategoria = await _context.Kategorie.FindAsync(id);
            if (kategoria != null)
            {
                _context.Kategorie.Remove(kategoria);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Zabezpieczenie przed błędami współbieżności podczas edycji
        private bool KategoriaExists(int id)
        {
            return _context.Kategorie.Any(e => e.KategoriaId == id);
        }
    }
}