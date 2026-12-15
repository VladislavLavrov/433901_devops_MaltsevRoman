namespace ChargeOptimization.Models
{
    public class OptimizationModel
    {
        public List<ChargeMaterial> Materials { get; set; } = new();

        // Ограничения по химическому составу, %
        public double SiMin { get; set; } = 2.3;
        public double SiMax { get; set; } = 2.6;

        public double MnMin { get; set; } = 0.37;
        public double MnMax { get; set; } = 3.1;

        public double CrMin { get; set; } = 1.4;
        public double CrMax { get; set; } = 3.4;

        public double NiMin { get; set; } = 0.7;
        public double NiMax { get; set; } = 1.5;

        // Исходные данные для варианта 2
        public static OptimizationModel CreateVariant2()
        {
            return new OptimizationModel
            {
                Materials = new List<ChargeMaterial>
                {
                    new ChargeMaterial
                    {
                        Id = 1,
                        Name = "Чугун литейный хромоникелевый",
                        Si = 2.95, Mn = 0.55, Cr = 2.45, Ni = 1.2,
                        Price = 75.5, MinShare = 45, MaxShare = 75
                    },

                    new ChargeMaterial
                    {
                        Id = 2,
                        Name = "Чугун литейный коксовый",
                        Si = 3.64, Mn = 0.78, Cr = 0, Ni = 0,
                        Price = 68, MinShare = 0, MaxShare = 100
                    },

                    new ChargeMaterial
                    {
                        Id = 3,
                        Name = "Чугун зеркальный",
                        Si = 2, Mn = 23.4, Cr = 0, Ni = 0,
                        Price = 97, MinShare = 10, MaxShare = 20
                    },

                    new ChargeMaterial
                    {
                        Id = 4,
                        Name = "Лом чугунный",
                        Si = 1.5, Mn = 0.7, Cr = 0, Ni = 0,
                        Price = 36.2, MinShare = 6, MaxShare = 15
                    },

                    new ChargeMaterial
                    {
                        Id = 5,
                        Name = "Лом стальной",
                        Si = 0.5, Mn = 0.5, Cr = 0, Ni = 0,
                        Price = 34.3, MinShare = 6, MaxShare = 15
                    },

                    new ChargeMaterial
                    {
                        Id = 6,
                        Name = "Возврат",
                        Si = 0.4, Mn = 0.65, Cr = 0, Ni = 0,
                        Price = 36.2, MinShare = 12, MaxShare = 40
                    },

                    new ChargeMaterial
                    {
                        Id = 7,
                        Name = "Ферромарганец",
                        Si = 2, Mn = 84.5, Cr = 0, Ni = 0,
                        Price = 120, MinShare = 0, MaxShare = 100
                    }
                }
            };
        }
    }
}