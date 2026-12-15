
namespace ChargeOptimization.Models;

public class OptimizationRunMaterial
{
    public int Id { get; set; }

    public int OptimizationRunId { get; set; }

    public string MaterialName { get; set; } = string.Empty;

    public double Share { get; set; }

    public OptimizationRun OptimizationRun { get; set; } = null!;
}
