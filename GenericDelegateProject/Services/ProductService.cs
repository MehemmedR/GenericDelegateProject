using GenericDelegateProject.Models;
using YourProject.Exceptions;
using YourProject.Interfaces;

namespace YourProject.Services
{
    public class ProductService : IBaseService<Product>
    {
        private readonly List<Product> _products = new();

        public List<Product> GetAll()
        {
            return _products;
        }

        public Product GetById(int id)
        {
            Func<Product, bool> predicate = p => p.Id == id;

            var product = _products.FirstOrDefault(predicate);

            if (product == null)
                throw new NotFoundException($"Product with ID {id} not found");

            return product;
        }

        public void Delete(int id)
        {
            Func<Product, bool> predicate = p => p.Id == id;

            var product = _products.FirstOrDefault(predicate);

            if (product == null)
                throw new NotFoundException($"Product with ID {id} not found");

            _products.Remove(product);
        }

        public List<Product> Search(Func<Product, bool> predicate)
        {
            return _products.Where(predicate).ToList();
        }

        public List<Product> SearchByColor(string color)
        {
            return Search(p => p.Color != null &&
                               p.Color.Contains(color, StringComparison.OrdinalIgnoreCase));
        }
    }
}
