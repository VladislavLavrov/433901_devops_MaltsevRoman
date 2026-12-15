namespace ChargeOptimization.Models
{
    public class ChargeMaterial
    {
        public int Id { get; set; }

        // Название материала
        public string Name { get; set; } = "";

        // Химический состав, %
        public double Si { get; set; }
        public double Mn { get; set; }
        public double Cr { get; set; }
        public double Ni { get; set; }

        // Цена одной тонны
        public double Price { get; set; }

        // Минимальная и максимальная доля материала, %
        public double MinShare { get; set; }
        public double MaxShare { get; set; }
    }
}