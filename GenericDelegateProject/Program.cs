using GenericDelegateProject.Models;
using YourProject.Exceptions;
using YourProject.Services;

namespace YourProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var categoryService = new CategoryService();
            var productService = new ProductService();

            categoryService.GetAll().AddRange(new[]
            {
                new Category { Id = 1, Name = "Electronics" },
                new Category { Id = 2, Name = "Clothes" },
                new Category { Id = 3, Name = "Books" }
            });

            Console.WriteLine("------ CATEGORY SEARCH (name='oo') ------");
            var catResults = categoryService.SearchByName("oo");
            foreach (var c in catResults)
                Console.WriteLine($"{c.Id} - {c.Name}");

            productService.GetAll().AddRange(new[]
            {
                new Product { Id = 1, Name = "Phone", Color = "Black", Price = 999, Weight = 0.3 },
                new Product { Id = 2, Name = "Laptop", Color = "Gray", Price = 1999, Weight = 1.5 },
                new Product { Id = 3, Name = "Headphones", Color = "Black", Price = 199, Weight = 0.2 }
            });

            Console.WriteLine("\n------ PRODUCT SEARCH (color='black') ------");
            var prodResults = productService.SearchByColor("black");
            foreach (var p in prodResults)
                Console.WriteLine($"{p.Id} - {p.Name} - {p.Color}");

            Console.WriteLine("\n------ GET PRODUCT BY ID (2) ------");
            try
            {
                var product = productService.GetById(2);
                Console.WriteLine($"{product.Id} - {product.Name} - {product.Color}");
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\n------ DELETE PRODUCT (ID:1) ------");
            try
            {
                productService.Delete(1);
                Console.WriteLine("Product deleted.");
            }
            catch (NotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\n------ ALL PRODUCTS AFTER DELETE ------");
            foreach (var p in productService.GetAll())
                Console.WriteLine($"{p.Id} - {p.Name}");
        }
    }
}
