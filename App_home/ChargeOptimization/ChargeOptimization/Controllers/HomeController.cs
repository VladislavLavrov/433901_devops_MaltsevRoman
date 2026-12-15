using ChargeOptimization.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using ChargeOptimization.Models;
using ChargeOptimization.Services;
using ClosedXML.Excel;

namespace ChargeOptimization.Controllers
{
    public class HomeController : Controller
    {
        private readonly ChargeOptimizer _optimizer;
        private readonly ApplicationDbContext _context;

        public HomeController(
            ChargeOptimizer optimizer,
            ApplicationDbContext context)
        {
            _optimizer = optimizer;
            _context = context;
        }
        // Загрузка исходных данных варианта 2

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = OptimizationModel.CreateVariant2();

            model.Materials = await _context.ChargeMaterials
                .OrderBy(m => m.Id)
                .ToListAsync();

            return View(model);
        }

        // Получение изменённых пользователем данных и расчёт

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Calculate(OptimizationModel model)
        {
            if (model.Materials == null || model.Materials.Count != 7)
            {
                ViewBag.Error = "Необходимо указать все 7 материалов.";
                return View("Index", model);
            }

            foreach (var material in model.Materials)
            {
                if (string.IsNullOrWhiteSpace(material.Name) ||
                    material.Price < 0 ||
                    material.MinShare < 0 ||
                    material.MaxShare > 100 ||
                    material.MinShare > material.MaxShare)
                {
                    ViewBag.Error = "Проверьте названия, цены и границы долей материалов.";
                    return View("Index", model);
                }

                if (material.Si < 0 || material.Mn < 0 ||
                    material.Cr < 0 || material.Ni < 0)
                {
                    ViewBag.Error = "Содержание химических элементов не может быть отрицательным.";
                    return View("Index", model);
                }
            }

            if (model.SiMin < 0 || model.MnMin < 0 ||
                model.CrMin < 0 || model.NiMin < 0 ||
                model.SiMin > model.SiMax ||
                model.MnMin > model.MnMax ||
                model.CrMin > model.CrMax ||
                model.NiMin > model.NiMax)
            {
                ViewBag.Error = "Проверьте ограничения химического состава.";
                return View("Index", model);
            }

            var result = _optimizer.Optimize(model);

            ViewBag.Result = result;

            if (result.Success)
            {
                var run = new OptimizationRun
                {
                    CreatedAt = DateTime.Now,
                    Success = result.Success,
                    Message = result.Message,
                    TotalCost = result.TotalCost,
                    Si = result.Si,
                    Mn = result.Mn,
                    Cr = result.Cr,
                    Ni = result.Ni
                };

                for (int i = 0; i < model.Materials.Count; i++)
                {
                    run.Materials.Add(new OptimizationRunMaterial
                    {
                        MaterialName = model.Materials[i].Name,
                        Share = result.Shares[i]
                    });
                }

                _context.OptimizationRuns.Add(run);
                await _context.SaveChangesAsync();
            }

            return View("Index", model);
        }

        // Экспорт исходных данных и результатов расчёта в Excel
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ExportExcel(OptimizationModel model)
        {
            // Проверяем количество материалов
            if (model.Materials == null || model.Materials.Count != 7)
            {
                return BadRequest("Необходимо передать все 7 материалов.");
            }

            // Повторно выполняем оптимизацию по переданным данным
            var result = _optimizer.Optimize(model);

            if (!result.Success)
            {
                return BadRequest("Не удалось выполнить оптимизацию.");
            }

            using var workbook = new XLWorkbook();

            // ==========================================
            // ЛИСТ 1. ИСХОДНЫЕ ДАННЫЕ
            // ==========================================

            var sourceSheet = workbook.Worksheets.Add("Исходные данные");

            sourceSheet.Cell("A1").Value = "Исходные данные для оптимизации шихты";
            sourceSheet.Range("A1:I1").Merge();

            sourceSheet.Cell("A1").Style.Font.Bold = true;
            sourceSheet.Cell("A1").Style.Font.FontSize = 14;

            string[] headers =
            {
        "№",
        "Материал",
        "Si, %",
        "Mn, %",
        "Cr, %",
        "Ni, %",
        "Цена",
        "Мин. доля, %",
        "Макс. доля, %"
    };

            for (int i = 0; i < headers.Length; i++)
            {
                sourceSheet.Cell(3, i + 1).Value = headers[i];
            }

            // Записываем материалы
            for (int i = 0; i < model.Materials.Count; i++)
            {
                var material = model.Materials[i];

                int row = i + 4;

                sourceSheet.Cell(row, 1).Value = i + 1;
                sourceSheet.Cell(row, 2).Value = material.Name;
                sourceSheet.Cell(row, 3).Value = material.Si;
                sourceSheet.Cell(row, 4).Value = material.Mn;
                sourceSheet.Cell(row, 5).Value = material.Cr;
                sourceSheet.Cell(row, 6).Value = material.Ni;
                sourceSheet.Cell(row, 7).Value = material.Price;
                sourceSheet.Cell(row, 8).Value = material.MinShare;
                sourceSheet.Cell(row, 9).Value = material.MaxShare;
            }

            // Оформление таблицы
            sourceSheet.Range("A3:I3").Style.Font.Bold = true;
            sourceSheet.Range("A3:I3").Style.Fill.BackgroundColor = XLColor.LightBlue;

            // Ограничения химического состава
            sourceSheet.Cell("A13").Value = "Ограничения химического состава";

            sourceSheet.Cell("A14").Value = "Элемент";
            sourceSheet.Cell("B14").Value = "Минимум";
            sourceSheet.Cell("C14").Value = "Максимум";

            string[] elements = { "Si", "Mn", "Cr", "Ni" };

            double[] minimums =
            {
        model.SiMin,
        model.MnMin,
        model.CrMin,
        model.NiMin
    };

            double[] maximums =
            {
        model.SiMax,
        model.MnMax,
        model.CrMax,
        model.NiMax
    };

            for (int i = 0; i < 4; i++)
            {
                sourceSheet.Cell(15 + i, 1).Value = elements[i];
                sourceSheet.Cell(15 + i, 2).Value = minimums[i];
                sourceSheet.Cell(15 + i, 3).Value = maximums[i];
            }

            sourceSheet.Columns().AdjustToContents();


            // ==========================================
            // ЛИСТ 2. РЕЗУЛЬТАТЫ РАСЧЁТА
            // ==========================================

            var resultSheet = workbook.Worksheets.Add("Результаты расчёта");

            resultSheet.Cell("A1").Value = "Результаты оптимизации состава шихты";
            resultSheet.Range("A1:E1").Merge();

            resultSheet.Cell("A1").Style.Font.Bold = true;
            resultSheet.Cell("A1").Style.Font.FontSize = 14;

            string[] resultHeaders =
            {
        "№",
        "Материал",
        "Оптимальная доля, %",
        "Цена",
        "Стоимость компонента"
    };

            for (int i = 0; i < resultHeaders.Length; i++)
            {
                resultSheet.Cell(3, i + 1).Value = resultHeaders[i];
            }

            // Записываем результаты оптимизации
            for (int i = 0; i < model.Materials.Count; i++)
            {
                var material = model.Materials[i];

                double share = result.Shares[i];

                int row = i + 4;

                resultSheet.Cell(row, 1).Value = i + 1;
                resultSheet.Cell(row, 2).Value = material.Name;
                resultSheet.Cell(row, 3).Value = share;
                resultSheet.Cell(row, 4).Value = material.Price;

                resultSheet.Cell(row, 5).Value =
                    share * material.Price / 100.0;
            }

            resultSheet.Range("A3:E3").Style.Font.Bold = true;
            resultSheet.Range("A3:E3").Style.Fill.BackgroundColor = XLColor.LightGreen;

            // Общая стоимость и сумма долей
            resultSheet.Cell("B12").Value = "Сумма долей, %";
            resultSheet.Cell("C12").Value = result.Shares.Sum();

            resultSheet.Cell("B13").Value = "Минимальная стоимость шихты";
            resultSheet.Cell("C13").Value = result.TotalCost;


            // ==========================================
            // ИТОГОВЫЙ ХИМИЧЕСКИЙ СОСТАВ
            // ==========================================

            resultSheet.Cell("A16").Value = "Итоговый химический состав";

            resultSheet.Cell("A17").Value = "Элемент";
            resultSheet.Cell("B17").Value = "Получено, %";
            resultSheet.Cell("C17").Value = "Минимум, %";
            resultSheet.Cell("D17").Value = "Максимум, %";
            resultSheet.Cell("E17").Value = "Проверка";

            string[] names = { "Si", "Mn", "Cr", "Ni" };

            double[] values =
            {
        result.Si,
        result.Mn,
        result.Cr,
        result.Ni
    };

            for (int i = 0; i < 4; i++)
            {
                int row = 18 + i;

                resultSheet.Cell(row, 1).Value = names[i];
                resultSheet.Cell(row, 2).Value = values[i];
                resultSheet.Cell(row, 3).Value = minimums[i];
                resultSheet.Cell(row, 4).Value = maximums[i];

                bool valid =
                    values[i] >= minimums[i] - 0.0001 &&
                    values[i] <= maximums[i] + 0.0001;

                resultSheet.Cell(row, 5).Value =
                    valid ? "В норме" : "Нарушение";
            }

            resultSheet.Range("A17:E17").Style.Font.Bold = true;
            resultSheet.Range("A17:E17").Style.Fill.BackgroundColor = XLColor.LightGreen;

            resultSheet.Columns().AdjustToContents();

            // Формируем файл
            using var stream = new MemoryStream();

            workbook.SaveAs(stream);

            string fileName = $"Расчет_шихты_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName
            );
        }
    }
}
