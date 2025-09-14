using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Chicken_Hatchery.Models;

namespace Chicken_Hatchery.Controllers
{
    public class HatcheriesController : Controller
    {
        private readonly DPROJECTSCHICKEN_HATCHERYCHICKEN_HATCHERYDBMDFContext _context;

        public HatcheriesController(DPROJECTSCHICKEN_HATCHERYCHICKEN_HATCHERYDBMDFContext context)
        {
            _context = context;
        }

        // GET: Hatcheries
        public async Task<IActionResult> Index()
        {
            return View(await _context.Hatchery.ToListAsync());
        }

        // GET: Hatcheries/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hatchery = await _context.Hatchery
                .FirstOrDefaultAsync(m => m.Number == id);
            if (hatchery == null)
            {
                return NotFound();
            }

            return View(hatchery);
        }

        // GET: Hatcheries/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Hatcheries/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Number,ProcessingType,Capacity,Location,LastCheck")] Hatchery hatchery)
        {
            if (ModelState.IsValid)
            {
                _context.Add(hatchery);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(hatchery);
        }

        // GET: Hatcheries/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hatchery = await _context.Hatchery.FindAsync(id);
            if (hatchery == null)
            {
                return NotFound();
            }
            return View(hatchery);
        }

        // POST: Hatcheries/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Number,ProcessingType,Capacity,Location,LastCheck")] Hatchery hatchery)
        {
            if (id != hatchery.Number)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(hatchery);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!HatcheryExists(hatchery.Number))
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
            return View(hatchery);
        }

        // GET: Hatcheries/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var hatchery = await _context.Hatchery
                .FirstOrDefaultAsync(m => m.Number == id);
            if (hatchery == null)
            {
                return NotFound();
            }

            return View(hatchery);
        }

        // POST: Hatcheries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hatchery = await _context.Hatchery.FindAsync(id);
            _context.Hatchery.Remove(hatchery);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool HatcheryExists(int id)
        {
            return _context.Hatchery.Any(e => e.Number == id);
        }
    }
}
