using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MVC_project.DataSeeding;
using MVC_project.Entities;

namespace MVC_project
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var Context = scope.ServiceProvider.GetRequiredService<AppDBContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pendingMigrations = (await Context.Database.GetPendingMigrationsAsync()).ToList();

            if(pendingMigrations.Count > 0)
            {
                logger.LogInformation("Applying pending migrations");
                await Context.Database.MigrateAsync();
            }
            var seedfilesPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");
            await PlanDataSeeding.seedAsync(Context, seedfilesPath, logger);

            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var RoleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            await IdentityDataSeeding.SeedIdentityAsync(RoleManager, userManager, logger);
        }
    }
}
