using System.Collections.Generic;

namespace CropManagementSystem.Models
{
    public class DashboardViewModel
    {
        public int TotalCrops { get; set; }
        public int TotalVarieties { get; set; }
        public decimal TotalYieldKg { get; set; }

        public string TopVarietyName { get; set; }
        public decimal TopYieldPerSqM { get; set; }

        public Season CurrentSeason { get; set; }
        public List<string> RecommendedVarieties { get; set; } = new List<string>();

        
        public List<string> ChartLabels { get; set; } = new List<string>();
        public List<decimal> ChartValues { get; set; } = new List<decimal>();
    }
}