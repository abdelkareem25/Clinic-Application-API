using ClinicApplication.Contexts;
using ClinicApplication.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace ClinicApplication
{
    public static class ProgramExtentions
    {
        public static async Task MigrationAndSeedAsync(this WebApplication app)
        {
            try
            {
                using var scope = app.Services.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<ClinicDbContext>();
                var logger = scope.ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();
                var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToString();
                if (pending.Count()>0)
                {
                    logger.LogInformation($"Applying {pending.Count()} pending Migrations");
                    await dbContext.Database.MigrateAsync();
                }

                var filePaths = Path.Combine(app.Environment.ContentRootPath, "DataSeeding", "Files");
                await ClinicDataSeeder.SeedAsync(dbContext, filePaths, logger);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Caught error: {ex.Message}");
                throw;
            }
        }
    }
}
