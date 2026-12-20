
using backend.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Auth
{
    public static class AuthSeeder
    {
        public static async Task SeedAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            var dispatcherPassword =
                configuration["Auth:DispatcherPassword"];

            var mechanicPassword =
                configuration["Auth:MechanicPassword"];

            if (string.IsNullOrWhiteSpace(dispatcherPassword) ||
                string.IsNullOrWhiteSpace(mechanicPassword))
            {
                throw new InvalidOperationException(
                    "Не заданы пароли учебных пользователей.");
            }

            using var scope = services.CreateScope();

            var context = scope.ServiceProvider
                .GetRequiredService<AppDbContext>();

            var hasher = new PasswordHasher<backend.Models.AppUser>();

            var dispatcher = await context.Users
                .Include(u => u.Role)
                .SingleOrDefaultAsync(u => u.Role.Code == "Диспетчер");

            var mechanic = await context.Users
                .Include(u => u.Role)
                .SingleOrDefaultAsync(u => u.Role.Code == "Механик");

            if (dispatcher == null || mechanic == null)
            {
                throw new InvalidOperationException(
                    "В таблице users должны существовать диспетчер и механик.");
            }

            if (string.IsNullOrEmpty(dispatcher.Username))
                dispatcher.Username = "dispatcher";

            if (string.IsNullOrEmpty(dispatcher.PasswordHash))
            {
                dispatcher.PasswordHash = hasher.HashPassword(
                    dispatcher, dispatcherPassword);
            }

            if (string.IsNullOrEmpty(mechanic.Username))
                mechanic.Username = "mechanic";

            if (string.IsNullOrEmpty(mechanic.PasswordHash))
            {
                mechanic.PasswordHash = hasher.HashPassword(
                    mechanic, mechanicPassword);
            }

            await context.SaveChangesAsync();
        }
    }
}
