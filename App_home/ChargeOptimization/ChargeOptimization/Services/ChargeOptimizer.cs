
using ChargeOptimization.Models;
using Google.OrTools.LinearSolver;

namespace ChargeOptimization.Services
{
    public class ChargeOptimizer
    {
        public OptimizationResult Optimize(OptimizationModel model)
        {
            // Создаём линейный решатель GLOP
            Solver solver = Solver.CreateSolver("GLOP");

            if (solver == null)
            {
                return new OptimizationResult
                {
                    Success = false,
                    Message = "Не удалось создать решатель GLOP."
                };
            }

            int count = model.Materials.Count;

            // Переменные: доли материалов в процентах
            Variable[] x = new Variable[count];

            for (int i = 0; i < count; i++)
            {
                var material = model.Materials[i];

                x[i] = solver.MakeNumVar(
                    material.MinShare,
                    material.MaxShare,
                    $"x{i + 1}"
                );
            }

            // Ограничение: сумма долей равна 100%
            Constraint totalShare = solver.MakeConstraint(100, 100);

            for (int i = 0; i < count; i++)
            {
                totalShare.SetCoefficient(x[i], 1);
            }

            // Ограничения по химическому составу
            AddElementConstraint(
                solver, x, model, m => m.Si,
                model.SiMin, model.SiMax, "Si");

            AddElementConstraint(
                solver, x, model, m => m.Mn,
                model.MnMin, model.MnMax, "Mn");

            AddElementConstraint(
                solver, x, model, m => m.Cr,
                model.CrMin, model.CrMax, "Cr");

            AddElementConstraint(
                solver, x, model, m => m.Ni,
                model.NiMin, model.NiMax, "Ni");

            // Целевая функция: минимизация стоимости одной тонны
            Objective objective = solver.Objective();

            for (int i = 0; i < count; i++)
            {
                objective.SetCoefficient(
                    x[i],
                    model.Materials[i].Price / 100.0
                );
            }

            objective.SetMinimization();

            // Запускаем оптимизацию
            Solver.ResultStatus status = solver.Solve();

            if (status != Solver.ResultStatus.OPTIMAL)
            {
                return new OptimizationResult
                {
                    Success = false,
                    Message = "Не удалось найти оптимальное решение."
                };
            }

            // Сохраняем найденные доли материалов
            var result = new OptimizationResult
            {
                Success = true,
                Message = "Оптимальное решение найдено.",
                TotalCost = objective.Value()
            };

            for (int i = 0; i < count; i++)
            {
                result.Shares.Add(x[i].SolutionValue());
            }

            // Рассчитываем итоговый химический состав шихты
            result.Si = CalculateElement(model, result.Shares, m => m.Si);
            result.Mn = CalculateElement(model, result.Shares, m => m.Mn);
            result.Cr = CalculateElement(model, result.Shares, m => m.Cr);
            result.Ni = CalculateElement(model, result.Shares, m => m.Ni);

            return result;
        }

        // Добавление ограничения по одному химическому элементу
        private void AddElementConstraint(
            Solver solver,
            Variable[] x,
            OptimizationModel model,
            Func<ChargeMaterial, double> selector,
            double min,
            double max,
            string name)
        {
            // Умножаем границы на 100, так как доли заданы в процентах
            Constraint constraint = solver.MakeConstraint(
                min * 100,
                max * 100,
                name
            );

            for (int i = 0; i < model.Materials.Count; i++)
            {
                double coefficient = selector(model.Materials[i]);

                constraint.SetCoefficient(x[i], coefficient);
            }
        }

        // Расчёт содержания химического элемента в готовой шихте
        private double CalculateElement(
            OptimizationModel model,
            List<double> shares,
            Func<ChargeMaterial, double> selector)
        {
            double result = 0;

            for (int i = 0; i < model.Materials.Count; i++)
            {
                result += selector(model.Materials[i]) * shares[i];
            }

            return result / 100.0;
        }
    }
}
