
using ChargeOptimization.Models;
using Microsoft.EntityFrameworkCore;

namespace ChargeOptimization.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(ApplicationDbContext context)
    {
        await context.Database.MigrateAsync();

        if (await context.ChargeMaterials.AnyAsync())
            return;

        var initialModel = OptimizationModel.CreateVariant2();

        context.ChargeMaterials.AddRange(initialModel.Materials);

        await context.SaveChangesAsync();
    }
}
