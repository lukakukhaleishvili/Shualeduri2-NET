
using Microsoft.EntityFrameworkCore;

namespace shualeduri2;

class Program
{
    static void Main()
    {
        using var db = new StoreContext();

        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();

        // Seed categories
        var laptops = new Category { Name = "Laptops" };
        var phones = new Category { Name = "Phones" };
        var accessories = new Category { Name = "Accessories" };
        var tablets = new Category { Name = "Tablets" };

        db.Categories.AddRange(laptops, phones, accessories, tablets);
        db.SaveChanges();

        // Seed products
        db.Products.AddRange(
            new Product { Name = "Dell XPS 13", Price = 3200m, Stock = 5, CategoryId = laptops.Id },
            new Product { Name = "Lenovo ThinkPad", Price = 2800m, Stock = 0, CategoryId = laptops.Id },
            new Product { Name = "MacBook Air", Price = 3500m, Stock = 3, CategoryId = laptops.Id },

            new Product { Name = "iPhone 15", Price = 2900m, Stock = 7, CategoryId = phones.Id },
            new Product { Name = "Galaxy S24", Price = 2600m, Stock = 4, CategoryId = phones.Id },

            new Product { Name = "USB-C Cable", Price = 25.50m, Stock = 100, CategoryId = accessories.Id },
            new Product { Name = "Mouse", Price = 45m, Stock = 0, CategoryId = accessories.Id },
            new Product { Name = "Keyboard", Price = 120m, Stock = 15, CategoryId = accessories.Id }
        );

        db.SaveChanges();

        // 1. Products with stock > 0 and price > 1000
        Console.WriteLine("-- 1 --");

        var expensiveProducts = db.Products
            .Where(p => p.Stock > 0 && p.Price > 1000)
            .OrderByDescending(p => (double)p.Price)
            .ToList();

        foreach (var product in expensiveProducts)
            Console.WriteLine($"{product.Name,-15} {product.Price:F2}");

        // 2. Products with category names
        Console.WriteLine("\n-- 2 --");

        var productsWithCategories = db.Products
            .Include(p => p.Category)
            .OrderBy(p => p.Category.Name)
            .ThenBy(p => p.Name)
            .ToList();

        foreach (var product in productsWithCategories)
            Console.WriteLine($"{product.Category.Name} {product.Name}");


        Console.WriteLine("\n-- 3 --");



        var statistics = db.Products
            .GroupBy(p => p.Category.Name)
            .Select(g => new
            {
                Category = g.Key,
                Count = g.Count(),
                AveragePrice = g.Average(p => (double)p.Price),
                StockValue = g.Sum(p => (double)p.Price * p.Stock)
            })
            .ToList();

        Console.WriteLine("Category      Count  Avg price  Stock value");

        foreach (var item in statistics)
        {
            Console.WriteLine(
                $"{item.Category,-14} {item.Count,-6} " +
                $"{item.AveragePrice,9:F2} {item.StockValue,12:F2}"
            );
        }

        // 4. Empty categories
        Console.WriteLine("\n-- 4 --");

        var emptyCategories = db.Categories
            .Where(c => !c.Products.Any())
            .ToList();

        foreach (var category in emptyCategories)
            Console.WriteLine(category.Name);

        // 5. Update Accessories prices
        Console.WriteLine("\n-- 5 --");

        var accessoryProducts = db.Products
            .Include(p => p.Category)
            .Where(p => p.Category.Name == "Accessories")
            .ToList();

        foreach (var product in accessoryProducts)
            product.Price *= 0.9m;

        int saved = db.SaveChanges();

        Console.WriteLine($"Saved: {saved}");

        foreach (var product in accessoryProducts.OrderBy(p => p.Name))
            Console.WriteLine($"{product.Name,-12}{product.Price,8:F2}");

        // 6. Delete products with Stock == 0
        Console.WriteLine("\n-- 6 --");

        var productsToDelete = db.Products
            .Where(p => p.Stock == 0)
            .ToList();

        db.Products.RemoveRange(productsToDelete);

        int deleted = db.SaveChanges();

        Console.WriteLine($"Deleted: {deleted}");

        int remaining = db.Products.Count();

        Console.WriteLine($"Products left: {remaining}");
    }
}
