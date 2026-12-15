
using ChargeOptimization.Models;
using Microsoft.EntityFrameworkCore;

namespace ChargeOptimization.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<ChargeMaterial> ChargeMaterials { get; set; }

    public DbSet<OptimizationRun> OptimizationRuns { get; set; }

    public DbSet<OptimizationRunMaterial> OptimizationRunMaterials { get; set; }
}
