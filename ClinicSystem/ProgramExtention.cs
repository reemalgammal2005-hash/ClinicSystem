using ClinicSystem.Context;
using ClinicSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem
{
    public static class ProgramExtention
    {
        public static async Task<WebApplication> MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

            if (pending.Count > 0)
            {
                await dbContext.Database.MigrateAsync(); // Update-Database
            }
            var folderPath = Path.Combine(app.Environment.ContentRootPath, "Files");

            await ClinicDataSeeding.SeedAsync(dbContext, folderPath);

            return app;
        }
    }
}
