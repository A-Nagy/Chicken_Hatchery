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
    public class ChickenCyclesController : Controller
    {
        private readonly DPROJECTSCHICKEN_HATCHERYCHICKEN_HATCHERYDBMDFContext _context;

        public ChickenCyclesController(DPROJECTSCHICKEN_HATCHERYCHICKEN_HATCHERYDBMDFContext context)
        {
            _context = context;
        }

        // GET: ChickenCycles
        public async Task<IActionResult> Index()
        {
            return View(await _context.ChickenCycle.ToListAsync());
        }

        // GET: ChickenCycles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chickenCycle = await _context.ChickenCycle
                .FirstOrDefaultAsync(m => m.Number == id);
            if (chickenCycle == null)
            {
                return NotFound();
            }

            return View(chickenCycle);
        }

        // GET: ChickenCycles/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ChickenCycles/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Number,ReceivedDate,DudeDate,CycleDuration,Type,Quantity,ReceivedWeight,DudeWeight")] ChickenCycle chickenCycle)
        {
            if (ModelState.IsValid)
            {
                _context.Add(chickenCycle);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(chickenCycle);
        }

        // GET: ChickenCycles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chickenCycle = await _context.ChickenCycle.FindAsync(id);
            if (chickenCycle == null)
            {
                return NotFound();
            }
            return View(chickenCycle);
        }

        // POST: ChickenCycles/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Number,ReceivedDate,DudeDate,CycleDuration,Type,Quantity,ReceivedWeight,DudeWeight")] ChickenCycle chickenCycle)
        {
            if (id != chickenCycle.Number)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(chickenCycle);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChickenCycleExists(chickenCycle.Number))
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
            return View(chickenCycle);
        }

        // GET: ChickenCycles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var chickenCycle = await _context.ChickenCycle
                .FirstOrDefaultAsync(m => m.Number == id);
            if (chickenCycle == null)
            {
                return NotFound();
            }

            return View(chickenCycle);
        }

        // POST: ChickenCycles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var chickenCycle = await _context.ChickenCycle.FindAsync(id);
            _context.ChickenCycle.Remove(chickenCycle);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChickenCycleExists(int id)
        {
            return _context.ChickenCycle.Any(e => e.Number == id);
        }
    }
}
