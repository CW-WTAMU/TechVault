using Microsoft.EntityFrameworkCore;
using TechVault.Data;
using TechVault.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=techvault.db"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();

    if (!db.Products.Any())
    {
        db.Products.AddRange(

            new Product { Name = "ApexStrike Keyboard", Description = "Mechanical gaming keyboard with RGB lighting.", Category = "Keyboard", Price = 89.99, ImageUrl = "images/keyboard.jpg", Manufacturer = "TechVault" },

            new Product { Name = "ShadowClick Mouse", Description = "Lightweight gaming mouse with high DPI sensor.", Category = "Mouse", Price = 49.99, ImageUrl = "images/mouse.jpg", Manufacturer = "TechVault" },

            new Product { Name = "NovaSound Headset", Description = "Surround sound gaming headset with noise cancellation.", Category = "Headset", Price = 79.99, ImageUrl = "images/headset.jpg", Manufacturer = "TechVault" },

            new Product { Name = "TitanForce GPU", Description = "High performance graphics card for gaming.", Category = "GPU", Price = 699.99, ImageUrl = "images/gpu.jpg", Manufacturer = "NVIDIA" },

            new Product { Name = "Phantom Monitor", Description = "27-inch 144Hz gaming monitor.", Category = "Monitor", Price = 299.99, ImageUrl = "images/monitor.jpg", Manufacturer = "Acer" },

            new Product { Name = "HyperCore CPU", Description = "8-core processor designed for gaming.", Category = "CPU", Price = 399.99, ImageUrl = "images/cpu.jpg", Manufacturer = "Intel" },

            new Product { Name = "StormBreaker Laptop", Description = "Gaming laptop with RTX graphics.", Category = "Laptop", Price = 1499.99, ImageUrl = "images/laptop.jpg", Manufacturer = "ASUS" },

            new Product { Name = "Inferno Chair", Description = "Ergonomic gaming chair with lumbar support.", Category = "Chair", Price = 249.99, ImageUrl = "images/chair.jpg", Manufacturer = "SecretLab" },

            new Product { Name = "Echo Speakers", Description = "Desktop gaming speakers with surround sound.", Category = "Speakers", Price = 119.99, ImageUrl = "images/speakers.jpg", Manufacturer = "Logitech" },

            new Product { Name = "NightPulse Mousepad", Description = "Extended RGB gaming mousepad.", Category = "Accessory", Price = 39.99, ImageUrl = "images/mousepad.jpg", Manufacturer = "Razer" },

            new Product { Name = "Velocity RAM", Description = "32GB DDR5 high-speed memory kit.", Category = "RAM", Price = 189.99, ImageUrl = "images/ram.jpg", Manufacturer = "Corsair" },

            new Product { Name = "CrystalCase", Description = "Tempered glass gaming PC case.", Category = "Case", Price = 129.99, ImageUrl = "images/case.jpg", Manufacturer = "NZXT" },

            new Product { Name = "SilentStorm Fan Kit", Description = "RGB cooling fan kit for PCs.", Category = "Cooling", Price = 79.99, ImageUrl = "images/fans.jpg", Manufacturer = "Cooler Master" },

            new Product { Name = "CyberDrive SSD", Description = "1TB NVMe solid state drive.", Category = "Storage", Price = 149.99, ImageUrl = "images/ssd.jpg", Manufacturer = "Samsung" },

            new Product { Name = "BattleMic Pro", Description = "USB gaming microphone for streaming.", Category = "Microphone", Price = 99.99, ImageUrl = "images/mic.jpg", Manufacturer = "Blue" },

            new Product { Name = "Fusion Webcam", Description = "1080p webcam for streaming and gaming.", Category = "Webcam", Price = 69.99, ImageUrl = "images/webcam.jpg", Manufacturer = "Logitech" },

            new Product { Name = "Quantum Router", Description = "High-speed gaming router.", Category = "Networking", Price = 199.99, ImageUrl = "images/router.jpg", Manufacturer = "Netgear" },

            new Product { Name = "Pulse Controller", Description = "Wireless gaming controller.", Category = "Controller", Price = 59.99, ImageUrl = "images/controller.jpg", Manufacturer = "Xbox" },

            new Product { Name = "Nebula Desk", Description = "Large gaming desk with cable management.", Category = "Desk", Price = 329.99, ImageUrl = "images/desk.jpg", Manufacturer = "IKEA" },

            new Product { Name = "CoreLite Keyboard", Description = "Compact 60% gaming keyboard.", Category = "Keyboard", Price = 69.99, ImageUrl = "images/keyboard2.jpg", Manufacturer = "SteelSeries" },

            new Product { Name = "Rogue Elite Mouse", Description = "Wireless esports gaming mouse.", Category = "Mouse", Price = 129.99, ImageUrl = "images/mouse2.jpg", Manufacturer = "Logitech" },

            new Product { Name = "UltraView Monitor", Description = "32-inch curved gaming monitor.", Category = "Monitor", Price = 449.99, ImageUrl = "images/monitor2.jpg", Manufacturer = "Samsung" },

            new Product { Name = "Blaze Headphones", Description = "Noise isolating gaming headphones.", Category = "Headset", Price = 89.99, ImageUrl = "images/headphones.jpg", Manufacturer = "HyperX" },

            new Product { Name = "Frost Cooling System", Description = "Liquid cooling solution for gaming PCs.", Category = "Cooling", Price = 159.99, ImageUrl = "images/liquidcool.jpg", Manufacturer = "Corsair" },

            new Product { Name = "Titanium Power Supply", Description = "850W fully modular PSU.", Category = "Power Supply", Price = 179.99, ImageUrl = "images/psu.jpg", Manufacturer = "EVGA" }

        );

        db.SaveChanges();

        var firstProduct = db.Products.First();
        var secondProduct = db.Products.Skip(1).First();
        var thirdProduct = db.Products.Skip(2).First();

        db.Reviews.AddRange(

            new Review
            {
                Username = "Cade",
                Rating = 5,
                Comment = "Amazing keyboard with great RGB lighting.",
                ProductId = firstProduct.ProductId
            },

            new Review
            {
                Username = "Jordan",
                Rating = 4,
                Comment = "Very responsive mouse for competitive gaming.",
                ProductId = secondProduct.ProductId
            },

            new Review
            {
                Username = "Alex",
                Rating = 5,
                Comment = "Comfortable headset with excellent sound quality.",
                ProductId = thirdProduct.ProductId
            }

        );

        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();