using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CropManagementSystem.Models
{
    public enum Season
    {
        [Display(Name = "Spring")] Spring,
        [Display(Name = "Summer")] Summer,
        [Display(Name = "Autumn")] Autumn,
        [Display(Name = "Winter")] Winter
    }

    public class Crop
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a crop name.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "The name must be between 2 and 50 characters.")]
        [Display(Name = "Crop Name")]
        public string Name { get; set; }

        public ICollection<Variety> Varieties { get; set; } = new List<Variety>();
    }

    public class Variety
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter a variety name.")]
        [Display(Name = "Variety Name")]
        public string Name { get; set; }

        [Range(1, 1000, ErrorMessage = "Days to maturity must be between 1 and 1000.")]
        [Display(Name = "Days to Maturity")]
        public int DaysToMaturity { get; set; }

        [Display(Name = "Planting Season")]
        public Season PlantingSeason { get; set; }

        [Display(Name = "Crop")]
        public int CropId { get; set; }
        public Crop? Crop { get; set; }

        public ICollection<YieldRecord> Yields { get; set; } = new List<YieldRecord>();
    }

    public class YieldRecord
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Harvest date is required.")]
        [Display(Name = "Harvest Date")]
        public DateTime HarvestDate { get; set; }

        [Range(0.1, 1000000, ErrorMessage = "Yield must be greater than 0 kg.")]
        [Display(Name = "Yield (kg)")]
        public decimal QuantityKg { get; set; }

        [Range(0.1, 1000000, ErrorMessage = "Area must be greater than 0 sq.m.")]
        [Display(Name = "Planted Area (sq.m)")]
        public decimal AreaSquareMeters { get; set; }

        [Display(Name = "Variety")]
        public int VarietyId { get; set; }
        public Variety? Variety { get; set; }
    }
}