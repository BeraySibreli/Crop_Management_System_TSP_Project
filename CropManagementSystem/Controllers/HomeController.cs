using CropManagementSystem.Data;
using CropManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace CropManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        
        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new DashboardViewModel();

            viewModel.TotalCrops = await _context.Crops.CountAsync();
            viewModel.TotalVarieties = await _context.Varieties.CountAsync();

            var allYields = await _context.YieldRecords.Include(y => y.Variety).ToListAsync();
            viewModel.TotalYieldKg = allYields.Sum(y => y.QuantityKg);

            
            var yieldByVariety = allYields
                .Where(y => y.Variety != null)
                .GroupBy(y => y.Variety.Name)
                .Select(g => new {
                    VarietyName = g.Key,
                    TotalYield = g.Sum(y => y.QuantityKg)
                })
                .ToList();

            
            viewModel.ChartLabels = yieldByVariety.Select(v => v.VarietyName).ToList();
            viewModel.ChartValues = yieldByVariety.Select(v => v.TotalYield).ToList();

            if (allYields.Any())
            {
                var topRecord = allYields
                    .OrderByDescending(y => y.AreaSquareMeters > 0 ? y.QuantityKg / y.AreaSquareMeters : 0)
                    .FirstOrDefault();

                if (topRecord != null && topRecord.Variety != null)
                {
                    viewModel.TopVarietyName = topRecord.Variety.Name;
                    viewModel.TopYieldPerSqM = Math.Round(topRecord.QuantityKg / topRecord.AreaSquareMeters, 2);
                }
            }

            int currentMonth = DateTime.Now.Month;
            viewModel.CurrentSeason = currentMonth switch
            {
                >= 3 and <= 5 => Season.Spring,
                >= 6 and <= 8 => Season.Summer,
                >= 9 and <= 11 => Season.Autumn,
                _ => Season.Winter
            };

            viewModel.RecommendedVarieties = await _context.Varieties
                .Where(v => v.PlantingSeason == viewModel.CurrentSeason)
                .Select(v => v.Name)
                .ToListAsync();

            return View(viewModel);
        }


        public IActionResult Privacy()
        {
            return View();
        }
    }
}