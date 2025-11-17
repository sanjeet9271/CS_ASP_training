using Microsoft.EntityFrameworkCore;
using LearningWebAPI.Models;

namespace LearningWebAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options)
        {
        }
        
        // Add DbSets here as needed for exercises
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships here as needed
        }
    }
}
