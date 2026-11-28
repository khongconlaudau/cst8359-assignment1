using Assignment1.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Assignment1.Data
{
    public class DbInitializer
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            await context.Database.MigrateAsync();

            await EnsureRole(roleManager, "Organizer");
            await EnsureRole(roleManager, "Attendee");
            await EnsureUser(userManager, "organizer@test.com", "Organizer1!", "Organizer");
            await EnsureUser(userManager, "attendee@test.com", "Attendee1!", "Attendee");

            if (context.Events.Any())
            {
                return;
            }

            var events = new List<Event>
            {
                new Event
                {
                    Title = "Campus Career Fair",
                    Description = "Meet employers and explore internship opportunities.",
                    Date = new DateTime(2026, 12, 1, 10, 0, 0),
                    Location = "Gym",
                    BannerUrl = "https://placehold.co/1200x400?text=Campus+Career+Fair",
                    Attendees =
                    {
                        new Attendee { Id = "cf-john", Name = "John Wick ", Email = "john@example.com" },
                        new Attendee { Id = "cf-blair", Name = "Blair Singh", Email = "blair@example.com" }
                    }
                },
                new Event
                {
                    Title = "Tech Talk",
                    Description = "A short talk on building web applications with ASP.NET Core.",
                    Date = new DateTime(2027, 1, 15, 14, 0, 0),
                    Location = "Auditorium",
                    BannerUrl = "https://placehold.co/1200x400?text=Tech+Talk",
                    Attendees =
                    {
                        new Attendee { Id = "tt-casey", Name = "Casey Roy", Email = "casey@example.com" },
                        new Attendee { Id = "tt-dana", Name = "Dana Cole", Email = "dana@example.com" }
                    }
                },
                new Event
                {
                    Title = "Hack Night",
                    Description = "An evening build session for student project teams.",
                    Date = new DateTime(2027, 2, 5, 18, 0, 0),
                    Location = "Library",
                    BannerUrl = "https://placehold.co/1200x400?text=Hack+Night",
                    Attendees =
                    {
                        new Attendee { Id = "hn-evan", Name = "Evan Park", Email = "evan@example.com" },
                        new Attendee { Id = "hn-farah", Name = "Farah Ali", Email = "farah@example.com" }
                    }
                }
            };

            context.Events.AddRange(events);
            await context.SaveChangesAsync();
        }

        private static async Task EnsureRole(RoleManager<IdentityRole> roleManager, string role)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }

        private static async Task EnsureUser(UserManager<ApplicationUser> userManager, string email, string password, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(user, password);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(user, role))
            {
                var result = await userManager.AddToRoleAsync(user, role);
                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }
        }
    }
}
