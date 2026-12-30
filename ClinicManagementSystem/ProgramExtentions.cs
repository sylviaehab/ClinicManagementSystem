using ClinicManagementSystem.Contexts;
using ClinicManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace ClinicManagementSystem
{
    public static class ProgramExtentions
    {
        public static async Task<WebApplication> MigrateAndSeedAsync(this  WebApplication app)
        {
          var context=  app.Services.CreateScope().ServiceProvider.GetRequiredService<ClinicDbContext>();
           var logger = app.Services.CreateScope().ServiceProvider.GetRequiredService<ILogger<ClinicDbContext>>();

            var pendingMigrations = (await context.Database.GetPendingMigrationsAsync()).ToList();
            if(pendingMigrations.Any())
            {
                logger.LogInformation("Applying pending migrations: {Migrations}", string.Join(", ", pendingMigrations));
                await context.Database.MigrateAsync();
                logger.LogInformation("Migrations applied successfully.");
            }
            else
            {
                logger.LogInformation("No pending migrations found.");
            }

            var folderPath = Path.Combine(app.Environment.ContentRootPath,"DataSeeding","Files");


            await ClinicDataSeeder.SeedAsync(context, folderPath, logger);
            return app;
        }
    }
}
