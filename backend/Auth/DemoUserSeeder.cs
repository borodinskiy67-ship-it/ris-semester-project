using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Auth;

public static class DemoUserSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        var receiverPassword = configuration["DemoAccounts:ReceiverPassword"];
        var executorPassword = configuration["DemoAccounts:ExecutorPassword"];
        if (string.IsNullOrWhiteSpace(receiverPassword) || string.IsNullOrWhiteSpace(executorPassword)) return;

        var db = services.GetRequiredService<AppDbContext>();
        var hasher = services.GetRequiredService<IPasswordHasher<User>>();
        await db.Database.MigrateAsync();
        if (!await db.UserRoles.AnyAsync())
            db.UserRoles.AddRange(
                new UserRole { Code = "Принимающий", Name = "Принимающий" },
                new UserRole { Code = "Исполнитель", Name = "Исполнитель" },
                new UserRole { Code = "Guest", Name = "Гость" });
        if (!await db.TicketStatuses.AnyAsync())
            db.TicketStatuses.AddRange(
                new TicketStatus { Code = "New", Name = "Новая" },
                new TicketStatus { Code = "InProgress", Name = "В работе" },
                new TicketStatus { Code = "Closed", Name = "Закрыта" },
                new TicketStatus { Code = "Cancelled", Name = "Отменена" });
        await db.SaveChangesAsync();
        if (!await db.Equipment.AnyAsync())
        {
            db.Equipment.AddRange(
                new Equipment { Name = "Монитор Dell", InventoryNumber = "MON-001", Location = "Кабинет 201" },
                new Equipment { Name = "Проектор Epson", InventoryNumber = "PRJ-002", Location = "Актовый зал" },
                new Equipment { Name = "Системный блок Lenovo", InventoryNumber = "PC-003", Location = "Кабинет 105" });
            await db.SaveChangesAsync();
        }
        await AddIfMissing("receiver@ris.local", "Учебный принимающий", "Принимающий", receiverPassword);
        await AddIfMissing("executor@ris.local", "Учебный исполнитель", "Исполнитель", executorPassword);
        await db.SaveChangesAsync();

        async Task AddIfMissing(string email, string fullName, string role, string password)
        {
            if (await db.Users.AnyAsync(x => x.Email == email)) return;
            var user = new User { Email = email, Login = email, FullName = fullName, Role = role, CreatedAt = DateTime.UtcNow };
            user.PasswordHash = hasher.HashPassword(user, password);
            db.Users.Add(user);
        }
    }
}
