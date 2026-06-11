using Examen.Models.Entities;
using Examen.Models.Requests;
using Examen.Services.Interfaces;

namespace Examen.Api.Seeders;

public static class AdminSeeder
{
    public static async Task SeedAsync(IServiceProvider pServices, IConfiguration pConfiguration)
    {
        var settings = pConfiguration.GetSection("AdminSeed").Get<AdminSeedSettings>();
        if (settings is null || string.IsNullOrWhiteSpace(settings.Email))
            return;

        await using var scope = pServices.CreateAsyncScope();

        var adminService = scope.ServiceProvider.GetRequiredService<IAdminService>();
        var logger       = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
                               .CreateLogger("AdminSeeder");

        var result = await adminService.SeedAdminAsync(new SeedAdminRequest
        {
            Email       = settings.Email,
            Password    = settings.Password,
            FirstName   = settings.FirstName,
            LastName    = settings.LastName,
            BirthDate   = settings.BirthDate,
            JobPosition = settings.JobPosition
        }, CancellationToken.None);

        if (result.IsSuccess)
            logger.LogInformation("Admin seed completado. AdminId: {AdminId}.", result.Data);
    }
}
