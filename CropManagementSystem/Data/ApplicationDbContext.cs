using CropManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace CropManagementSystem.Data
{
    
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        
        public DbSet<Crop> Crops { get; set; }
        public DbSet<Variety> Varieties { get; set; }
        public DbSet<YieldRecord> YieldRecords { get; set; }
    }
}