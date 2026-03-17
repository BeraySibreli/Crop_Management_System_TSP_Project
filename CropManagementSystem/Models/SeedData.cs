using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;
using CropManagementSystem.Data;

namespace CropManagementSystem.Models
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new ApplicationDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>()))
            {
                context.Database.Migrate(); 

                
                if (context.Crops.Any())
                {
                    return;
                }


                var corn = new Crop { Name = "Corn" };
                var tomato = new Crop { Name = "Tomato" };
                var wheat = new Crop { Name = "Wheat" };
                var potato = new Crop { Name = "Potato" };
                var cucumber = new Crop { Name = "Cucumber" };
                var sunflower = new Crop { Name = "Sunflower" };

                context.Crops.AddRange(corn, tomato, wheat, potato, cucumber, sunflower);
                context.SaveChanges(); 

                
                var goldenBantam = new Variety { Name = "Golden Bantam", DaysToMaturity = 80, PlantingSeason = Season.Spring, CropId = corn.Id };
                var silverQueen = new Variety { Name = "Silver Queen", DaysToMaturity = 92, PlantingSeason = Season.Summer, CropId = corn.Id };

                var superSweet = new Variety { Name = "Super Sweet 100", DaysToMaturity = 65, PlantingSeason = Season.Spring, CropId = tomato.Id };
                var roma = new Variety { Name = "Roma VF", DaysToMaturity = 75, PlantingSeason = Season.Spring, CropId = tomato.Id };

                var redFife = new Variety { Name = "Red Fife", DaysToMaturity = 120, PlantingSeason = Season.Autumn, CropId = wheat.Id };

                var russetBurbank = new Variety { Name = "Russet Burbank", DaysToMaturity = 110, PlantingSeason = Season.Spring, CropId = potato.Id };
                var yukonGold = new Variety { Name = "Yukon Gold", DaysToMaturity = 90, PlantingSeason = Season.Spring, CropId = potato.Id };

                var marketmore = new Variety { Name = "Marketmore 76", DaysToMaturity = 60, PlantingSeason = Season.Summer, CropId = cucumber.Id };

                var mammoth = new Variety { Name = "Mammoth Russian", DaysToMaturity = 100, PlantingSeason = Season.Summer, CropId = sunflower.Id };

                context.Varieties.AddRange(goldenBantam, silverQueen, superSweet, roma, redFife, russetBurbank, yukonGold, marketmore, mammoth);
                context.SaveChanges();

                
                context.YieldRecords.AddRange(
                    
                    new YieldRecord { HarvestDate = DateTime.Now.AddDays(-10), QuantityKg = 1200.5m, AreaSquareMeters = 500, VarietyId = goldenBantam.Id },
                    new YieldRecord { HarvestDate = DateTime.Now.AddDays(-2), QuantityKg = 850.0m, AreaSquareMeters = 350, VarietyId = silverQueen.Id },

                    
                    new YieldRecord { HarvestDate = DateTime.Now.AddDays(-5), QuantityKg = 350.0m, AreaSquareMeters = 50, VarietyId = superSweet.Id },
                    new YieldRecord { HarvestDate = DateTime.Now.AddDays(-20), QuantityKg = 450.0m, AreaSquareMeters = 60, VarietyId = superSweet.Id },
                    new YieldRecord { HarvestDate = DateTime.Now.AddDays(-15), QuantityKg = 600.0m, AreaSquareMeters = 80, VarietyId = roma.Id },

                    
                    new YieldRecord { HarvestDate = DateTime.Now.AddDays(-30), QuantityKg = 2500.0m, AreaSquareMeters = 1000, VarietyId = redFife.Id },
                    new YieldRecord { HarvestDate = DateTime.Now.AddDays(-45), QuantityKg = 3100.0m, AreaSquareMeters = 1200, VarietyId = redFife.Id },

                    
                    new YieldRecord { HarvestDate = DateTime.Now.AddDays(-60), QuantityKg = 5000.0m, AreaSquareMeters = 800, VarietyId = russetBurbank.Id },
                    new YieldRecord { HarvestDate = DateTime.Now.AddDays(-50), QuantityKg = 3200.0m, AreaSquareMeters = 500, VarietyId = yukonGold.Id },

                    
                    new YieldRecord { HarvestDate = DateTime.Now.AddDays(-8), QuantityKg = 200.0m, AreaSquareMeters = 40, VarietyId = marketmore.Id },
                    new YieldRecord { HarvestDate = DateTime.Now.AddDays(-3), QuantityKg = 150.0m, AreaSquareMeters = 30, VarietyId = marketmore.Id },

                    
                    new YieldRecord { HarvestDate = DateTime.Now.AddDays(-25), QuantityKg = 950.0m, AreaSquareMeters = 400, VarietyId = mammoth.Id }
                );
                context.SaveChanges();
            }
        }
    }
}