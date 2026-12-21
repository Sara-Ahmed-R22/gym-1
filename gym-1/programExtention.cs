using gym_1.Context;
using gym_1.DataSeeding;
using Microsoft.EntityFrameworkCore;

namespace gym_1
{
    public static class programExtention
    {

        public static async Task<WebApplication> migrateAndSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            if((await dbContext.Database.GetAppliedMigrationsAsync()).Any())
            {
                await dbContext.Database.MigrateAsync();
            }
            

            var folderPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");
            await GymDataSeeding.seedAsync(dbContext, folderPath);

            return app;
        }
    }
}
