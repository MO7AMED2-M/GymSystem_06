using GymSystem_01.Context;
using GymSystem_01.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_01
{
    public static class ProgramExtension
    {
        public static async Task<WebApplication> MigrateSeed(this WebApplication app)
        {
            using var scops = app.Services.CreateAsyncScope();
            var dbContext = scops.ServiceProvider.GetRequiredService<GymDbContext>();

            if((await dbContext.Database.GetAppliedMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync();
            }
            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");


            await GymDataSeeding.SeedAsync(dbContext, folderPath);

            return app;
        }
    }
}
