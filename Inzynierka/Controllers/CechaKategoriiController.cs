using Inzynierka.Data;
using Inzynierka.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Inzynierka.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CechaKategoriiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CechaKategoriiController(ApplicationDbContext context)
        {
            _context = context;
        }
        // dopasowuje cechy do kategorii
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.CechyKategorii.Include(c => c.Kategoria);
            return View(await applicationDbContext.ToListAsync());
        }

        // wyświetla formularz dodawania nowej cechy i zapisuje ją w bazie
        public IActionResult Create()
        {
            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CechaKategorii cechaKategorii)
        {
            // Ignorujemy właściwości nawigacyjne przy walidacji
            ModelState.Remove("Kategoria");
            ModelState.Remove("CechyZasobow");

            if (ModelState.IsValid)
            {
                _context.CechyKategorii.Add(cechaKategorii);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa", cechaKategorii.KategoriaId);
            return View(cechaKategorii);
        }

        // pozwala zmienić nazwę cechy lub jej opcje
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var cechaKategorii = await _context.CechyKategorii.FindAsync(id);
            if (cechaKategorii == null) return NotFound();

            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa", cechaKategorii.KategoriaId);
            return View(cechaKategorii);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CechaKategorii cechaKategorii)
        {
            if (id != cechaKategorii.Id) return NotFound();


            ModelState.Remove("Kategoria");
            ModelState.Remove("CechyZasobow");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cechaKategorii);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CechaKategoriiExists(cechaKategorii.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa", cechaKategorii.KategoriaId);
            return View(cechaKategorii);
        }

        // obsługa kasowania obiektu z bazy
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cechaKategorii = await _context.CechyKategorii
                .Include(c => c.Kategoria)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (cechaKategorii == null)
            {
                return NotFound();
            }

            return View(cechaKategorii);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cechaKategorii = await _context.CechyKategorii.FindAsync(id);
            if (cechaKategorii != null)
            {
                _context.CechyKategorii.Remove(cechaKategorii);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CechaKategoriiExists(int id)
        {
            return _context.CechyKategorii.Any(e => e.Id == id);
        }
    }
}
