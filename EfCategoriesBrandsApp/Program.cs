using System;
using System.Linq;
using EfCategoriesBrandsApp.Data;
using EfCategoriesBrandsApp.Models;

namespace EfCategoriesBrandsApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            using var db = new AppDbContext();

            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ ===");
                Console.WriteLine("1. Додати категорію");
                Console.WriteLine("2. Додати бренд");
                Console.WriteLine("3. Додати продукт");
                Console.WriteLine("4. Soft delete продукт");
                Console.WriteLine("5. Вивести ProductDetailedProfile");
                Console.WriteLine("6. Кількість продуктів по брендах");
                Console.WriteLine("7. Середня ціна по категоріях");
                Console.WriteLine("8. Вивести продукти, відсортовані за брендом");
                Console.WriteLine("9. Хард видалення продуктів після soft delete");
                Console.WriteLine("0. Вихід");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": 
                        Console.Write("Назва категорії: ");
                        var name = Console.ReadLine();
                        Console.Write("Опис: ");
                        var desc = Console.ReadLine();
                        db.Categories.Add(new Category { Name = name, Description = desc });
                        db.SaveChanges();
                        Console.WriteLine("Категорію додано!");
                        break;

                    case "2": 
                        Console.Write("Назва бренду: ");
                        var brandName = Console.ReadLine();
                        db.Brands.Add(new Brand { Name = brandName });
                        db.SaveChanges();
                        Console.WriteLine("Бренд додано!");
                        break;

                    case "3": 
                        var cats = db.Categories.ToList();
                        if (!cats.Any()) { Console.WriteLine("Додайте категорію!"); break; }

                        var brands = db.Brands.ToList();
                        if (!brands.Any()) { Console.WriteLine("Додайте бренд!"); break; }

                        Console.WriteLine("Виберіть категорію за ID:");
                        foreach (var c in cats) Console.WriteLine($"{c.Id}: {c.Name}");
                        int catId;
                        while (!int.TryParse(Console.ReadLine(), out catId) || !cats.Any(c => c.Id == catId))
                            Console.Write("Введіть правильний ID: ");

                        Console.WriteLine("Виберіть бренд за ID:");
                        foreach (var b in brands) Console.WriteLine($"{b.Id}: {b.Name}");
                        int brandId;
                        while (!int.TryParse(Console.ReadLine(), out brandId) || !brands.Any(b => b.Id == brandId))
                            Console.Write("Введіть правильний ID: ");

                        Console.Write("Назва продукту: ");
                        var prodName = Console.ReadLine();
                        Console.Write("Опис продукту: ");
                        var prodDesc = Console.ReadLine();
                        Console.Write("Ціна: ");
                        decimal prodPrice;
                        while (!decimal.TryParse(Console.ReadLine(), out prodPrice)) Console.Write("Введіть число: ");

                        db.Products.Add(new Product
                        {
                            Name = prodName,
                            Description = prodDesc,
                            Price = prodPrice,
                            CategoryId = catId,
                            BrandId = brandId
                        });
                        db.SaveChanges();
                        Console.WriteLine("Продукт додано!");
                        break;

                    case "4": 
                        Console.Write("ID продукту для видалення: ");
                        if (int.TryParse(Console.ReadLine(), out int delId))
                        {
                            var prod = db.Products.Find(delId);
                            if (prod != null)
                            {
                                prod.IsDeleted = true;
                                db.SaveChanges();
                                Console.WriteLine("Продукт видалено (soft delete)!");
                            }
                        }
                        break;

                    case "5": 
                        var products = db.Products
                            .Where(p => !p.IsDeleted)
                            .Select(p => new
                            {
                                p.Name,
                                p.Description,
                                p.Price,
                                Category = p.Category.Name,
                                Brand = p.Brand.Name
                            }).ToList();

                        foreach (var p in products)
                            Console.WriteLine($"{p.Name} | {p.Description} | {p.Price} грн | Категорія: {p.Category} | Бренд: {p.Brand}");
                        break;

                    case "6": 
                        var brandGroups = db.Brands
                            .Select(b => new
                            {
                                b.Name,
                                Count = b.Products.Count(p => !p.IsDeleted)
                            }).ToList();
                        foreach (var g in brandGroups)
                            Console.WriteLine($"{g.Name}: {g.Count} продуктів");
                        break;

                    case "7": 
                        var catAvg = db.Categories
                            .Select(c => new
                            {
                                c.Name,
                                AvgPrice = c.Products.Where(p => !p.IsDeleted).Any() ? c.Products.Where(p => !p.IsDeleted).Average(p => p.Price) : 0
                            }).ToList();
                        foreach (var c in catAvg)
                            Console.WriteLine($"{c.Name}: середня ціна {c.AvgPrice:F2} грн");
                        break;

                    case "8": 
                        var prodsSorted = db.Products
                            .Where(p => !p.IsDeleted)
                            .OrderBy(p => p.Brand.Name)
                            .Select(p => new { p.Name, Brand = p.Brand.Name })
                            .ToList();
                        foreach (var p in prodsSorted)
                            Console.WriteLine($"{p.Name} | Бренд: {p.Brand}");
                        break;

                    case "9": 
                        var toDelete = db.Products.Where(p => p.IsDeleted && p.CreatedAt != default).ToList();
                        db.Products.RemoveRange(toDelete);
                        db.SaveChanges();
                        Console.WriteLine("Hard delete виконано!");
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний пункт меню!");
                        break;
                }
            }
        }
    }
}