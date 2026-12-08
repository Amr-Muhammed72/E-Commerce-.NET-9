using Ecom.Core.Constants;
using Ecom.Core.Entities;
using Ecom.Core.Entities.Identity;
using Ecom.Core.Entities.Orders;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace Ecom.Infrastructure.Data.Seed
{
    public static class DemoDataSeeder
    {
        public const string CustomerPassword = "Customer@123";

        private static readonly Random Rnd = new(42);

        private static readonly (string First, string Last, string Gender, string City)[] Customers =
        [
            ("Ahmed", "Hassan", "Male", "Cairo"),
            ("Mona", "Adel", "Female", "Giza"),
            ("Omar", "Khaled", "Male", "Alexandria"),
            ("Sara", "Mahmoud", "Female", "Cairo"),
            ("Youssef", "Ibrahim", "Male", "Mansoura"),
            ("Nour", "Samir", "Female", "Tanta"),
            ("Karim", "Fathy", "Male", "Giza"),
            ("Laila", "Mostafa", "Female", "Alexandria")
        ];

        private static readonly string[] Streets =
            ["Tahrir St", "El Haram St", "Abbas El Akkad St", "Corniche Rd", "Gamal Abdel Nasser St", "El Nasr Rd", "Mohamed Farid St"];

        private static readonly string[] Comments =
        [
            "Very good quality, recommended.",
            "Exactly like the pictures.",
            "Fast delivery and good packaging.",
            "Good value for the price.",
            "Not bad but could be better.",
            "Amazing! will buy again.",
            "Works fine so far.",
            null!
        ];

        public static async Task SeedAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            if (await context.Orders.AnyAsync())
                return;

            await SeedCatalogAsync(context);
            var users = await SeedCustomersAsync(context, userManager);
            await SeedCouponsAsync(context);
            await SeedOrdersAsync(context, users);
            await SeedReviewsAsync(context);
            await SeedWishlistAndCartsAsync(context, users);
        }

        private static async Task SeedCatalogAsync(ApplicationDbContext context)
        {
            var categories = await context.Categories.ToDictionaryAsync(c => c.Name);

            Category Get(string name, string description)
            {
                if (!categories.TryGetValue(name, out var category))
                {
                    category = new Category { Name = name, Description = description };
                    context.Categories.Add(category);
                    categories[name] = category;
                }
                return category;
            }

            var electronics = Get("Electronics", "");
            var fashion = Get("Fashion", "");
            var home = Get("Home & Kitchen", "");
            var books = Get("Books", "");
            var sports = Get("Sports", "Fitness equipment and outdoor gear");
            var beauty = Get("Beauty", "Skin care, perfumes and personal care");

            context.Products.AddRange(
                Product("Bluetooth Speaker", "Portable waterproof speaker with deep bass and 12h playtime.", 890, 45, electronics),
                Product("Power Bank 20000mAh", "Fast charging power bank with two USB ports and USB-C.", 750, 70, electronics, 900),
                Product("Gaming Mouse", "Wired gaming mouse, 16000 DPI with programmable buttons.", 680, 35, electronics),
                Product("4K Monitor 27 inch", "27 inch IPS 4K monitor with thin bezels.", 7800, 6, electronics, 8500),
                Product("Webcam Full HD", "1080p webcam with built in microphone.", 950, 22, electronics),
                Product("Denim Jacket", "Classic blue denim jacket, regular fit.", 1350, 25, fashion, 1600),
                Product("Classic Sneakers", "White leather sneakers for everyday use.", 1600, 40, fashion),
                Product("Hoodie", "Soft fleece hoodie with front pocket.", 720, 60, fashion),
                Product("Sunglasses", "UV400 polarized sunglasses.", 480, 3, fashion),
                Product("Air Fryer", "4.5L air fryer, cook with little or no oil.", 3200, 14, home, 3700),
                Product("Bed Sheets Set", "Cotton bed sheets set, queen size.", 990, 28, home),
                Product("Wall Clock", "Silent modern wall clock, 30cm.", 350, 50, home),
                Product("Electric Kettle", "1.7L stainless steel electric kettle.", 780, 33, home),
                Product("The Pragmatic Programmer", "Your journey to mastery, 20th anniversary edition.", 820, 15, books),
                Product("Deep Work", "Rules for focused success in a distracted world by Cal Newport.", 420, 20, books),
                Product("Rich Dad Poor Dad", "What the rich teach their kids about money by Robert Kiyosaki.", 300, 2, books),
                Product("Yoga Mat", "6mm non slip yoga mat with carry strap.", 350, 55, sports),
                Product("Adjustable Dumbbells", "Pair of adjustable dumbbells up to 20kg each.", 2600, 9, sports, 3000),
                Product("Football", "Size 5 training football.", 550, 30, sports),
                Product("Water Bottle", "1L BPA free sports water bottle.", 180, 100, sports),
                Product("Jump Rope", "Speed jump rope with adjustable length.", 120, 80, sports),
                Product("Face Moisturizer", "Daily moisturizer for all skin types, 50ml.", 420, 40, beauty),
                Product("Perfume 100ml", "Long lasting eau de parfum, 100ml.", 1900, 12, beauty, 2300),
                Product("Hair Dryer", "2000W hair dryer with 3 heat settings.", 1150, 18, beauty)
            );

            await context.SaveChangesAsync();

            var products = await context.Products.Include(p => p.Photos).ToListAsync();
            foreach (var product in products.Where(p => p.Photos.Count == 0))
            {
                product.Photos.Add(new Photo { ImageName = $"seed/products/{Slug(product.Name)}.jpg" });
                product.CreatedAt = DateTime.UtcNow.AddDays(-Rnd.Next(30, 200));
            }

            await context.SaveChangesAsync();
        }

        private static async Task<List<ApplicationUser>> SeedCustomersAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            var users = new List<ApplicationUser>();

            foreach (var c in Customers)
            {
                var email = $"{c.First.ToLower()}.{c.Last.ToLower()}@example.com";
                var user = await userManager.FindByEmailAsync(email);

                if (user is null)
                {
                    user = new ApplicationUser
                    {
                        Email = email,
                        UserName = email,
                        FirstName = c.First,
                        LastName = c.Last,
                        Gender = c.Gender,
                        PhoneNumber = $"010{Rnd.Next(10000000, 99999999)}",
                        EmailConfirmed = true,
                        CreatedAt = DateTime.UtcNow.AddDays(-Rnd.Next(150, 200))
                    };
                    await userManager.CreateAsync(user, CustomerPassword);
                    await userManager.AddToRoleAsync(user, Roles.Customer);
                }

                context.Addresses.Add(new Address
                {
                    UserId = user.Id,
                    FullName = $"{c.First} {c.Last}",
                    PhoneNumber = user.PhoneNumber ?? "01000000000",
                    Street = $"{Rnd.Next(1, 120)} {Streets[Rnd.Next(Streets.Length)]}",
                    City = c.City,
                    IsDefault = true
                });

                users.Add(user);
            }

            await context.SaveChangesAsync();
            return users;
        }

        private static async Task SeedCouponsAsync(ApplicationDbContext context)
        {
            if (await context.Coupons.AnyAsync())
                return;

            context.Coupons.AddRange(
                new Coupon { Code = "WELCOME10", DiscountPercent = 10, MaxDiscount = 200, MinOrderAmount = 0, ExpiresAt = DateTime.UtcNow.AddYears(1) },
                new Coupon { Code = "BIG50", DiscountPercent = 50, MaxDiscount = 500, MinOrderAmount = 3000, ExpiresAt = DateTime.UtcNow.AddMonths(3), UsageLimit = 20 },
                new Coupon { Code = "SUMMER25", DiscountPercent = 25, MinOrderAmount = 500, ExpiresAt = DateTime.UtcNow.AddMonths(-2) },
                new Coupon { Code = "OLD15", DiscountPercent = 15, MinOrderAmount = 0, ExpiresAt = DateTime.UtcNow.AddMonths(6), IsActive = false }
            );

            await context.SaveChangesAsync();
        }

        private static async Task SeedOrdersAsync(ApplicationDbContext context, List<ApplicationUser> users)
        {
            var products = await context.Products.Include(p => p.Photos).Where(p => p.Stock > 5).ToListAsync();
            var deliveryMethods = await context.DeliveryMethods.ToListAsync();
            var addresses = await context.Addresses.ToListAsync();
            var welcome = await context.Coupons.FirstAsync(c => c.Code == "WELCOME10");

            for (var i = 0; i < 40; i++)
            {
                var user = users[Rnd.Next(users.Count)];
                var address = addresses.First(a => a.UserId == user.Id);
                var delivery = deliveryMethods[Rnd.Next(deliveryMethods.Count)];
                var daysAgo = Rnd.Next(0, 175);
                var createdAt = DateTime.UtcNow.AddDays(-daysAgo).AddHours(-Rnd.Next(0, 23));

                var status = daysAgo switch
                {
                    < 8 => OrderStatus.Pending,
                    < 16 => OrderStatus.Processing,
                    < 24 => OrderStatus.Shipped,
                    _ => Rnd.Next(10) == 0 ? OrderStatus.Cancelled : OrderStatus.Delivered
                };
                var method = Rnd.Next(3) == 0 ? PaymentMethod.Card : PaymentMethod.CashOnDelivery;

                var items = products.Where(p => p.Stock > 4).OrderBy(_ => Rnd.Next()).Take(Rnd.Next(1, 4))
                    .Select(p => new OrderItem
                    {
                        ProductId = p.Id,
                        ProductName = p.Name,
                        PictureUrl = p.Photos.Select(x => x.ImageName).FirstOrDefault(),
                        UnitPrice = p.Price,
                        Quantity = Rnd.Next(1, 3)
                    }).ToList();

                var subtotal = items.Sum(x => x.UnitPrice * x.Quantity);
                var useCoupon = Rnd.Next(5) == 0;
                var discount = useCoupon ? welcome.CalculateDiscount(subtotal) : 0;

                var order = new Order
                {
                    UserId = user.Id,
                    BuyerEmail = user.Email!,
                    CreatedAt = createdAt,
                    UpdatedAt = status == OrderStatus.Pending ? null : createdAt.AddDays(Math.Min(daysAgo, 3)),
                    Status = status,
                    PaymentMethod = method,
                    PaymentStatus = PaymentFor(status, method),
                    PaymentReference = method == PaymentMethod.Card && status != OrderStatus.Pending ? $"MOCK-{Guid.NewGuid():N}"[..20].ToUpper() : null,
                    ShippingAddress = new ShippingAddress
                    {
                        FullName = address.FullName,
                        PhoneNumber = address.PhoneNumber,
                        Street = address.Street,
                        City = address.City
                    },
                    DeliveryMethodId = delivery.Id,
                    CouponCode = useCoupon ? welcome.Code : null,
                    Subtotal = subtotal,
                    Discount = discount,
                    ShippingCost = delivery.Price,
                    Total = subtotal - discount + delivery.Price,
                    Items = items
                };

                if (status != OrderStatus.Cancelled)
                {
                    foreach (var item in items)
                        products.First(p => p.Id == item.ProductId).Stock -= item.Quantity;

                    if (useCoupon)
                        welcome.TimesUsed++;
                }

                context.Orders.Add(order);
            }

            await context.SaveChangesAsync();
        }

        private static async Task SeedReviewsAsync(ApplicationDbContext context)
        {
            var delivered = await context.Orders
                .Where(o => o.Status == OrderStatus.Delivered)
                .Include(o => o.Items)
                .ToListAsync();

            var reviewed = new HashSet<(string, int)>();

            foreach (var order in delivered)
            {
                foreach (var item in order.Items.Where(_ => Rnd.Next(10) < 7))
                {
                    if (!reviewed.Add((order.UserId, item.ProductId)))
                        continue;

                    context.Reviews.Add(new Review
                    {
                        UserId = order.UserId,
                        ProductId = item.ProductId,
                        Rating = Rnd.Next(10) switch { 0 => 2, 1 or 2 => 3, < 6 => 4, _ => 5 },
                        Comment = Comments[Rnd.Next(Comments.Length)],
                        CreatedAt = order.CreatedAt.AddDays(Rnd.Next(4, 10))
                    });
                }
            }

            await context.SaveChangesAsync();

            var stats = await context.Reviews
                .GroupBy(r => r.ProductId)
                .Select(g => new { ProductId = g.Key, Average = g.Average(r => (double)r.Rating), Count = g.Count() })
                .ToListAsync();

            var products = await context.Products.ToListAsync();
            foreach (var s in stats)
            {
                var product = products.First(p => p.Id == s.ProductId);
                product.AverageRating = Math.Round(s.Average, 1);
                product.ReviewsCount = s.Count;
            }

            await context.SaveChangesAsync();
        }

        private static async Task SeedWishlistAndCartsAsync(ApplicationDbContext context, List<ApplicationUser> users)
        {
            var productIds = await context.Products.Where(p => p.Stock > 3).Select(p => p.Id).ToListAsync();

            foreach (var user in users)
            {
                foreach (var id in productIds.OrderBy(_ => Rnd.Next()).Take(Rnd.Next(1, 5)))
                    context.WishlistItems.Add(new WishlistItem { UserId = user.Id, ProductId = id });
            }

            foreach (var user in users.Take(3))
            {
                context.Carts.Add(new Cart
                {
                    UserId = user.Id,
                    Items = productIds.OrderBy(_ => Rnd.Next()).Take(Rnd.Next(1, 4))
                        .Select(id => new CartItem { ProductId = id, Quantity = Rnd.Next(1, 3) })
                        .ToList()
                });
            }

            await context.SaveChangesAsync();
        }

        private static PaymentStatus PaymentFor(OrderStatus status, PaymentMethod method) => (status, method) switch
        {
            (OrderStatus.Delivered, _) => PaymentStatus.Paid,
            (OrderStatus.Cancelled, PaymentMethod.Card) => PaymentStatus.Refunded,
            (OrderStatus.Pending, _) => PaymentStatus.Pending,
            (_, PaymentMethod.Card) => PaymentStatus.Paid,
            _ => PaymentStatus.Pending
        };

        private static Product Product(string name, string description, decimal price, int stock, Category category, decimal? oldPrice = null) => new()
        {
            Name = name,
            Description = description,
            Price = price,
            OldPrice = oldPrice,
            Stock = stock,
            Category = category
        };

        public static string Slug(string name) => Regex.Replace(name.ToLowerInvariant(), "[^a-z0-9]+", "-").Trim('-');
    }
}
