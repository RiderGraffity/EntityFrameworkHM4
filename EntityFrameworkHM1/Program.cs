using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EntityFrameworkHM1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new CategoryesContext();
            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            SeedData(db);


            var brandStats = db.Brands
                .Select(b => new { b.Name, Count = b.Products.Count })
                .ToList();
            brandStats.ForEach(b => Console.WriteLine($"{b.Name}: {b.Count}"));


            var catStats = db.Categories
                .Select(c => new { c.Name, AvgPrice = c.Products.Any() ? c.Products.Average(p => p.Price) : 0 })
                .ToList();
            catStats.ForEach(c => Console.WriteLine($"{c.Name}: {c.AvgPrice:F2} grn"));


            var sortedProducts = db.Products
                .Include(p => p.Brand)
                .OrderBy(p => p.Brand.Name)
                .ToList();
            sortedProducts.ForEach(p => Console.WriteLine($"[{p.Brand.Name}] {p.Name} - {p.Price}"));


            var detailedProfiles = db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Select(p => new ProductDetailedProfile
                {
                    Name = p.Name,
                    Price = p.Price,
                    CategoryName = p.Category.Name,
                    BrandName = p.Brand.Name,
                    IsDeleted = p.IsDeleted
                }).ToList();

            foreach (var dp in detailedProfiles)
                Console.WriteLine($"Product: {dp.Name}, Brand: {dp.BrandName}, Price: {dp.Price}");


            var productsToDelete = db.Products.Where(p => p.DeletedAt != null).ToList();
            db.Products.RemoveRange(productsToDelete);
            db.SaveChanges();
            Console.WriteLine($"Delited: {productsToDelete.Count}");

            Console.ReadKey();
        }

        static void SeedData(CategoryesContext db)
        {
            var apple = new Brand { Name = "Apple" };
            var samsung = new Brand { Name = "Samsung" };
            var bosch = new Brand { Name = "Bosch" };

            var cat1 = new Category { Name = "Electronika" };
            var cat2 = new Category { Name = "Home goods" };

            db.Brands.AddRange(apple, samsung, bosch);
            db.Categories.AddRange(cat1, cat2);

            var products = new List<Product>
            {
                new Product { Name = "iPhone 15", Price = 45000, Category = cat1, Brand = apple },
                new Product { Name = "S23 Ultra", Price = 40000, Category = cat1, Brand = samsung },
                new Product { Name = "Old Phone", Price = 1000, Category = cat1, Brand = samsung, IsDeleted = true, DeletedAt = DateTime.Now }, 
                new Product { Name = "Kettle", Price = 2000, Category = cat2, Brand = bosch },
                new Product { Name = "Broken Mixer", Price = 500, Category = cat2, Brand = bosch, IsDeleted = true, DeletedAt = DateTime.Now } 
            };

            db.Products.AddRange(products);
            db.SaveChanges();
        }
    }
}