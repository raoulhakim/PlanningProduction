using Microsoft.EntityFrameworkCore;
using PlanningProduction.Models;

namespace PlanningProduction.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<ProductionPlan> ProductionPlans { get; set; }
    }
}
