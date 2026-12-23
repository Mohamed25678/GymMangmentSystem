using GymMangmentSystemDemo_02.Context;
using GymMangmentSystemDemo_02.DataSeeding;
using GymMangmentSystemDemo_02.Entites.identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace GymMangmentSystemDemo_02.Extentions
{
    public static class ProgramExtentions
    {
        public async static Task MigratieAndSeedAsync( this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            var looger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var pending = (await dbContext.Database.GetPendingMigrationsAsync());
            if (pending.Count() > 0)
            {
                looger.LogInformation($"Apply Pending Migration With Count:{pending.Count()}");
                await dbContext.Database.MigrateAsync();
            }
            var folderSeedPath = Path.Combine(app.Environment.ContentRootPath, "wwroot", "files");
            await GymDataSeeding.SeedAsync(dbContext, folderSeedPath, looger);

            var roleManger = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManger = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();



            await IdentityDataSeeding.SeedIdentityAsync(userManger, roleManger, looger);
        }
    }
}
 