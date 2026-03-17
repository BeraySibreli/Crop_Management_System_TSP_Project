using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using CropManagementSystem.Data;
using CropManagementSystem.Models;

namespace CropManagementSystem.Controllers
{
    public class YieldRecordsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public YieldRecordsController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.YieldRecords.Include(y => y.Variety);
            return View(await applicationDbContext.ToListAsync());
        }

        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var yieldRecord = await _context.YieldRecords
                .Include(y => y.Variety)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (yieldRecord == null) return NotFound();

            return View(yieldRecord);
        }

        
        public IActionResult Create()
        {
            
            ViewData["VarietyId"] = new SelectList(_context.Varieties, "Id", "Name");
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,HarvestDate,QuantityKg,AreaSquareMeters,VarietyId")] YieldRecord yieldRecord)
        {
            if (ModelState.IsValid)
            {
                _context.Add(yieldRecord);
                await _context.SaveChangesAsync();


                TempData["Success"] = "Yield record successfully created!";
                return RedirectToAction(nameof(Index));
            }
            ViewData["VarietyId"] = new SelectList(_context.Varieties, "Id", "Name", yieldRecord.VarietyId);
            return View(yieldRecord);
        }

        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var yieldRecord = await _context.YieldRecords.FindAsync(id);
            if (yieldRecord == null) return NotFound();

            ViewData["VarietyId"] = new SelectList(_context.Varieties, "Id", "Name", yieldRecord.VarietyId);
            return View(yieldRecord);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,HarvestDate,QuantityKg,AreaSquareMeters,VarietyId")] YieldRecord yieldRecord)
        {
            if (id != yieldRecord.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(yieldRecord);
                    await _context.SaveChangesAsync();

                    
                    TempData["Success"] = "Yield record successfully updated!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!YieldRecordExists(yieldRecord.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["VarietyId"] = new SelectList(_context.Varieties, "Id", "Name", yieldRecord.VarietyId);
            return View(yieldRecord);
        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var yieldRecord = await _context.YieldRecords
                .Include(y => y.Variety)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (yieldRecord == null) return NotFound();

            return View(yieldRecord);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var yieldRecord = await _context.YieldRecords.FindAsync(id);
            if (yieldRecord != null)
            {
                _context.YieldRecords.Remove(yieldRecord);
                await _context.SaveChangesAsync();

                
                TempData["Success"] = "Yield record successfully deleted!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool YieldRecordExists(int id)
        {
            return _context.YieldRecords.Any(e => e.Id == id);
        }
    }
}