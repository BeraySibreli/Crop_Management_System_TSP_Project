using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CropManagementSystem.Data;
using CropManagementSystem.Models;

namespace CropManagementSystem.Controllers
{
    public class CropsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CropsController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index()
        {
            return View(await _context.Crops.ToListAsync());
        }


        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var crop = await _context.Crops.FirstOrDefaultAsync(m => m.Id == id);
            if (crop == null) return NotFound();

            return View(crop);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name")] Crop crop)
        {
            
            if (ModelState.IsValid)
            {
                _context.Add(crop);
                await _context.SaveChangesAsync();

                
                TempData["Success"] = "Crop successfully created!";

                return RedirectToAction(nameof(Index));
            }
            return View(crop);
        }

        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var crop = await _context.Crops.FindAsync(id);
            if (crop == null) return NotFound();

            return View(crop);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] Crop crop)
        {
            if (id != crop.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(crop);
                    await _context.SaveChangesAsync();

                    
                    TempData["Success"] = "Crop successfully updated!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CropExists(crop.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(crop);
        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var crop = await _context.Crops.FirstOrDefaultAsync(m => m.Id == id);
            if (crop == null) return NotFound();

            return View(crop);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var crop = await _context.Crops.FindAsync(id);
            if (crop != null)
            {
                _context.Crops.Remove(crop);
                await _context.SaveChangesAsync();

                
                TempData["Success"] = "Crop successfully deleted!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool CropExists(int id)
        {
            return _context.Crops.Any(e => e.Id == id);
        }
    }
}