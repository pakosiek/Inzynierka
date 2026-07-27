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
    public class GatunekController : Controller
    {
        private readonly ApplicationDbContext _context;

        public GatunekController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Gatunek
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Gatunki.Include(g => g.Kategoria);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Gatunek/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gatunek = await _context.Gatunki
                .Include(g => g.Kategoria)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (gatunek == null)
            {
                return NotFound();
            }

            return View(gatunek);
        }

        // GET: Gatunek/Create
        public IActionResult Create()
        {
            ViewBag.KategorieList = new SelectList(_context.Kategorie, "KategoriaId", "Nazwa");
            return View();
        }

        // POST: Gatunek/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Gatunek gatunek)
        {
            try
            {
                _context.Gatunki.Add(gatunek);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                ViewBag.KategorieList = new SelectList(_context.Gatunki, "KategoriaId", "Nazwa", gatunek.KategoriaId);
                return View(gatunek);
            }
        }

        // GET: Gatunek/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gatunek = await _context.Gatunki.FindAsync(id);
            if (gatunek == null)
            {
                return NotFound();
            }
            ViewBag.KategorieList = new SelectList(_context.Gatunki, "KategoriaId", "Nazwa", gatunek.KategoriaId);
            return View(gatunek);
        }

        // POST: Gatunek/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nazwa,KategoriaId")] Gatunek gatunek)
        {
            if (id != gatunek.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gatunek);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GatunekExists(gatunek.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.KategorieList = new SelectList(_context.Gatunki, "KategoriaId", "Nazwa", gatunek.KategoriaId);
            return View(gatunek);
        }

        // GET: Gatunek/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var gatunek = await _context.Gatunki
                .Include(g => g.Kategoria)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (gatunek == null)
            {
                return NotFound();
            }

            return View(gatunek);
        }

        // POST: Gatunek/Delete/5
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

        private bool GatunekExists(int id)
        {
            return _context.Gatunki.Any(e => e.Id == id);
        }
    }
}
