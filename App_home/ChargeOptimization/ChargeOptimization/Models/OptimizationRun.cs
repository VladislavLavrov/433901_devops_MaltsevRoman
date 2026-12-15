
namespace ChargeOptimization.Models;

public class OptimizationRun
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public bool Success { get; set; }

    public string Message { get; set; } = string.Empty;

    public double TotalCost { get; set; }

    public double Si { get; set; }

    public double Mn { get; set; }

    public double Cr { get; set; }

    public double Ni { get; set; }

    public List<OptimizationRunMaterial> Materials { get; set; } = new();
}
