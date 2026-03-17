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
    public class VarietiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VarietiesController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Varieties.Include(v => v.Crop);
            return View(await applicationDbContext.ToListAsync());
        }

        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var variety = await _context.Varieties
                .Include(v => v.Crop)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (variety == null)
            {
                return NotFound();
            }

            return View(variety);
        }

        
        public IActionResult Create()
        {
            ViewData["CropId"] = new SelectList(_context.Crops, "Id", "Name");
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,DaysToMaturity,PlantingSeason,CropId")] Variety variety)
        {
            if (ModelState.IsValid)
            {
                _context.Add(variety);
                await _context.SaveChangesAsync();

                
                TempData["Success"] = "Variety successfully created!";

                return RedirectToAction(nameof(Index));
            }
            ViewData["CropId"] = new SelectList(_context.Crops, "Id", "Name", variety.CropId);
            return View(variety);
        }

        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var variety = await _context.Varieties.FindAsync(id);
            if (variety == null)
            {
                return NotFound();
            }
            ViewData["CropId"] = new SelectList(_context.Crops, "Id", "Name", variety.CropId);
            return View(variety);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,DaysToMaturity,PlantingSeason,CropId")] Variety variety)
        {
            if (id != variety.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(variety);
                    await _context.SaveChangesAsync();

                    
                    TempData["Success"] = "Variety successfully updated!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VarietyExists(variety.Id))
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
            ViewData["CropId"] = new SelectList(_context.Crops, "Id", "Name", variety.CropId);
            return View(variety);
        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var variety = await _context.Varieties
                .Include(v => v.Crop)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (variety == null)
            {
                return NotFound();
            }

            return View(variety);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var variety = await _context.Varieties.FindAsync(id);
            if (variety != null)
            {
                _context.Varieties.Remove(variety);
                await _context.SaveChangesAsync();

                
                TempData["Success"] = "Variety successfully deleted!";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool VarietyExists(int id)
        {
            return _context.Varieties.Any(e => e.Id == id);
        }
    }
}