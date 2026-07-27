using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Inzynierka.Data;
using Inzynierka.Models;

namespace Inzynierka.Controllers
{
    public class CechaKategoriiController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CechaKategoriiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: CechaKategorii
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.CechyKategorii.Include(c => c.Kategoria);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: CechaKategorii/Details/5
        public async Task<IActionResult> Details(int? id)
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

        public IActionResult Create()
        {
            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa");
            return View();
        }

        // POST: CechaKategorii/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CechaKategorii cechaKategorii)
        {
            try
            {
                _context.CechyKategorii.Add(cechaKategorii);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa", cechaKategorii.KategoriaId);
                return View(cechaKategorii);
            }
        }

        // GET: CechaKategorii/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var cechaKategorii = await _context.CechyKategorii.FindAsync(id);
            if (cechaKategorii == null) return NotFound();

            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa", cechaKategorii.KategoriaId);
            return View(cechaKategorii);
        }

        // POST: CechaKategorii/Edit/5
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

        // GET: CechaKategorii/Delete/5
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

        // POST: CechaKategorii/Delete/5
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
