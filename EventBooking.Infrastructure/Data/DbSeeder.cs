using EventBooking.Application.Common;
using EventBooking.Domain.Entities;
using EventBooking.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EventBooking.Infrastructure.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        await context.Database.MigrateAsync();

        // 1. Seed Roles
        string[] roles = [AppRoles.Admin, AppRoles.Organizer, AppRoles.Attendee];
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // 2. Seed Users
        await SeedUserAsync(userManager, "System Admin", "admin@eventbooking.com", "Admin@123", AppRoles.Admin);
        var organizer = await SeedUserAsync(userManager, "Tech Events Organizer", "organizer@eventbooking.com", "Organizer@123", AppRoles.Organizer);
        await SeedUserAsync(userManager, "Test Attendee", "attendee@eventbooking.com", "Attendee@123", AppRoles.Attendee);

        // 3. Seed Categories & Sample Event
        if (!await context.Categories.AnyAsync())
        {
            var techCategory = new Category { Name = "Technology", Description = "Tech conferences & workshops" };
            var musicCategory = new Category { Name = "Music", Description = "Concerts & live performances" };

            context.Categories.AddRange(techCategory, musicCategory);
            await context.SaveChangesAsync();

            var sampleEvent = new Event
            {
                Title = "Cairo .NET Developers Summit",
                Description = "Full-day conference covering ASP.NET Core, Cloud, and AI.",
                StartDate = DateTime.UtcNow.AddDays(30),
                EndDate = DateTime.UtcNow.AddDays(30).AddHours(8),
                VenueName = "Greek Campus",
                Address = "Downtown, Cairo, Egypt",
                Status = EventStatus.Published,
                CategoryId = techCategory.Id,
                OrganizerId = organizer.Id,
                TicketTypes = new List<TicketType>
                {
                    new() { Name = "Regular", Price = 250m, TotalQuantity = 100, AvailableQuantity = 100 },
                    new() { Name = "VIP", Price = 600m, TotalQuantity = 20, AvailableQuantity = 20 }
                }
            };

            context.Events.Add(sampleEvent);
            await context.SaveChangesAsync();
        }
    }

    private static async Task<ApplicationUser> SeedUserAsync(
        UserManager<ApplicationUser> userManager,
        string fullName, string email, string password, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is not null) return user;

        user = new ApplicationUser { FullName = fullName, Email = email, UserName = email };
        await userManager.CreateAsync(user, password);
        await userManager.AddToRoleAsync(user, role);
        return user;
    }
}