using Ecom.Core.Constants;
using Ecom.Core.Entities;
using Ecom.Core.Entities.Identity;
using Ecom.Core.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Ecom.Infrastructure.Data.Seed
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var provider = scope.ServiceProvider;
            var context = provider.GetRequiredService<ApplicationDbContext>();
            var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger(nameof(DbInitializer));

            if (context.Database.IsRelational())
                await context.Database.MigrateAsync();

            await SeedRolesAsync(provider.GetRequiredService<RoleManager<IdentityRole>>());
            await SeedAdminAsync(provider.GetRequiredService<UserManager<ApplicationUser>>(),
                provider.GetRequiredService<IOptions<AdminSettings>>().Value, logger);
            await SeedCatalogAsync(context);
            await SeedDeliveryMethodsAsync(context);

            if (provider.GetRequiredService<IConfiguration>().GetValue<bool>("SeedDemoData"))
                await DemoDataSeeder.SeedAsync(context, provider.GetRequiredService<UserManager<ApplicationUser>>());
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            foreach (var role in new[] { Roles.Admin, Roles.Customer })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        private static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager, AdminSettings settings, ILogger logger)
        {
            if (string.IsNullOrWhiteSpace(settings.Email) || await userManager.FindByEmailAsync(settings.Email) is not null)
                return;

            var admin = new ApplicationUser
            {
                Email = settings.Email,
                UserName = settings.Email,
                FirstName = "Store",
                LastName = "Admin",
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, settings.Password);
            if (!result.Succeeded)
            {
                logger.LogError("Admin seeding failed: {Errors}", string.Join(", ", result.Errors.Select(e => e.Description)));
                return;
            }

            await userManager.AddToRolesAsync(admin, [Roles.Admin, Roles.Customer]);
        }

        private static async Task SeedCatalogAsync(ApplicationDbContext context)
        {
            if (await context.Categories.AnyAsync())
                return;

            var electronics = new Category { Name = "Electronics", Description = "Phones, laptops and accessories" };
            var fashion = new Category { Name = "Fashion", Description = "Clothes, shoes and bags" };
            var home = new Category { Name = "Home & Kitchen", Description = "Everything for your home" };
            var books = new Category { Name = "Books", Description = "Novels, self development and tech books" };

            context.Categories.AddRange(electronics, fashion, home, books);

            context.Products.AddRange(
                new Product { Name = "Wireless Headphones", Description = "Over-ear bluetooth headphones with noise cancelling and 30h battery.", Price = 1850, OldPrice = 2200, Stock = 25, Category = electronics },
                new Product { Name = "Smart Watch", Description = "Fitness tracking, heart rate monitor and notifications.", Price = 2400, Stock = 15, Category = electronics },
                new Product { Name = "USB-C Charger 65W", Description = "Fast charger for laptops and phones.", Price = 650, Stock = 60, Category = electronics },
                new Product { Name = "Mechanical Keyboard", Description = "RGB mechanical keyboard with brown switches.", Price = 1950, OldPrice = 2300, Stock = 8, Category = electronics },
                new Product { Name = "Cotton T-Shirt", Description = "100% cotton basic t-shirt, available in many colors.", Price = 299, Stock = 120, Category = fashion },
                new Product { Name = "Running Shoes", Description = "Lightweight running shoes with breathable mesh.", Price = 1450, OldPrice = 1700, Stock = 30, Category = fashion },
                new Product { Name = "Leather Wallet", Description = "Genuine leather slim wallet.", Price = 450, Stock = 4, Category = fashion },
                new Product { Name = "Non-stick Pan Set", Description = "3 pieces non-stick cooking pans.", Price = 1200, Stock = 20, Category = home },
                new Product { Name = "Coffee Maker", Description = "Drip coffee maker, 12 cups.", Price = 1650, Stock = 12, Category = home },
                new Product { Name = "Desk Lamp", Description = "LED desk lamp with adjustable brightness.", Price = 520, Stock = 40, Category = home },
                new Product { Name = "Clean Code", Description = "A handbook of agile software craftsmanship by Robert C. Martin.", Price = 750, Stock = 18, Category = books },
                new Product { Name = "Atomic Habits", Description = "An easy and proven way to build good habits by James Clear.", Price = 380, Stock = 3, Category = books }
            );

            await context.SaveChangesAsync();
        }

        private static async Task SeedDeliveryMethodsAsync(ApplicationDbContext context)
        {
            if (await context.DeliveryMethods.AnyAsync())
                return;

            context.DeliveryMethods.AddRange(
                new DeliveryMethod { Name = "Standard", Description = "Regular delivery", DeliveryTime = "3-5 days", Price = 50 },
                new DeliveryMethod { Name = "Express", Description = "Fast delivery", DeliveryTime = "1-2 days", Price = 100 },
                new DeliveryMethod { Name = "Store Pickup", Description = "Pick it up from our store", DeliveryTime = "Same day", Price = 0 }
            );

            await context.SaveChangesAsync();
        }
    }
}
