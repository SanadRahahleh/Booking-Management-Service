using BookingManagementService.Models;
using Microsoft.EntityFrameworkCore;

namespace BookingManagementService.Data;

/// <summary>
/// Adds a few sample resources and users to an empty demo database
/// so the online dashboard has something to book straight away.
/// </summary>
public static class DemoDataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Resources.AnyAsync() || await context.Users.AnyAsync())
        {
            return;
        }

        context.Resources.AddRange(
            new Resource { Id = "room-101", Name = "Meeting Room 101", Type = "Meeting Room" },
            new Resource { Id = "room-202", Name = "Board Room 202", Type = "Meeting Room" },
            new Resource { Id = "desk-07", Name = "Hot Desk 07", Type = "Desk" },
            new Resource { Id = "projector-1", Name = "Portable Projector", Type = "Equipment" });

        context.Users.AddRange(
            new User { Id = "user-demo-1", Name = "Demo User", Email = "demo.user@example.com" },
            new User { Id = "user-demo-2", Name = "Test Manager", Email = "test.manager@example.com" });

        await context.SaveChangesAsync();
    }
}
