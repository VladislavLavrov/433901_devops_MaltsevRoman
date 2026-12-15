namespace ChargeOptimization.Models
{
    public class OptimizationResult
    {
        public bool Success { get; set; }

        public string Message { get; set; } = "";

        // Минимальная стоимость одной тонны шихты
        public double TotalCost { get; set; }

        // Оптимальные доли материалов
        public List<double> Shares { get; set; } = new();

        // Полученный химический состав, %
        public double Si { get; set; }
        public double Mn { get; set; }
        public double Cr { get; set; }
        public double Ni { get; set; }
    }
}