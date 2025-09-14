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
    public class RelationshipsController : Controller
    {
        private readonly DPROJECTSCHICKEN_HATCHERYCHICKEN_HATCHERYDBMDFContext _context;

        public RelationshipsController(DPROJECTSCHICKEN_HATCHERYCHICKEN_HATCHERYDBMDFContext context)
        {
            _context = context;
        }

        // GET: Relationships
        public async Task<IActionResult> Index()
        {
            var dPROJECTSCHICKEN_HATCHERYCHICKEN_HATCHERYDBMDFContext = _context.Relationship.Include(r => r.CcNumberNavigation).Include(r => r.HNumberNavigation);
            return View(await dPROJECTSCHICKEN_HATCHERYCHICKEN_HATCHERYDBMDFContext.ToListAsync());
        }

        // GET: Relationships/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var relationship = await _context.Relationship
                .Include(r => r.CcNumberNavigation)
                .Include(r => r.HNumberNavigation)
                .FirstOrDefaultAsync(m => m.HNumber == id);
            if (relationship == null)
            {
                return NotFound();
            }

            return View(relationship);
        }

        // GET: Relationships/Create
        public IActionResult Create()
        {
            ViewData["CcNumber"] = new SelectList(_context.ChickenCycle, "Number", "Number");
            ViewData["HNumber"] = new SelectList(_context.Hatchery, "Number", "Number");
            return View();
        }

        // POST: Relationships/Create
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FeedQuantity,Vaccination,DayCount,DayLoss,HNumber,CcNumber")] Relationship relationship)
        {
            if (ModelState.IsValid)
            {
                _context.Add(relationship);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CcNumber"] = new SelectList(_context.ChickenCycle, "Number", "Number", relationship.CcNumber);
            ViewData["HNumber"] = new SelectList(_context.Hatchery, "Number", "Number", relationship.HNumber);
            return View(relationship);
        }

        // GET: Relationships/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var relationship = await _context.Relationship.FindAsync(id);
            if (relationship == null)
            {
                return NotFound();
            }
            ViewData["CcNumber"] = new SelectList(_context.ChickenCycle, "Number", "Number", relationship.CcNumber);
            ViewData["HNumber"] = new SelectList(_context.Hatchery, "Number", "Number", relationship.HNumber);
            return View(relationship);
        }

        // POST: Relationships/Edit/5
        // To protect from overposting attacks, please enable the specific properties you want to bind to, for 
        // more details see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FeedQuantity,Vaccination,DayCount,DayLoss,HNumber,CcNumber")] Relationship relationship)
        {
            if (id != relationship.HNumber)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(relationship);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RelationshipExists(relationship.HNumber))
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
            ViewData["CcNumber"] = new SelectList(_context.ChickenCycle, "Number", "Number", relationship.CcNumber);
            ViewData["HNumber"] = new SelectList(_context.Hatchery, "Number", "Number", relationship.HNumber);
            return View(relationship);
        }

        // GET: Relationships/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var relationship = await _context.Relationship
                .Include(r => r.CcNumberNavigation)
                .Include(r => r.HNumberNavigation)
                .FirstOrDefaultAsync(m => m.HNumber == id);
            if (relationship == null)
            {
                return NotFound();
            }

            return View(relationship);
        }

        // POST: Relationships/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var relationship = await _context.Relationship.FindAsync(id);
            _context.Relationship.Remove(relationship);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RelationshipExists(int id)
        {
            return _context.Relationship.Any(e => e.HNumber == id);
        }
    }
}
