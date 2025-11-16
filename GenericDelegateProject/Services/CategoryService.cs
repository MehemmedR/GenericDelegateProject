using GenericDelegateProject.Models;
using YourProject.Exceptions;
using YourProject.Interfaces;

namespace YourProject.Services
{
    public class CategoryService : IBaseService<Category>
    {
        private readonly List<Category> _categories = new();

        public List<Category> GetAll()
        {
            return _categories;
        }

        public Category GetById(int id)
        {
            Func<Category, bool> predicate = c => c.Id == id;

            var category = _categories.FirstOrDefault(predicate);

            if (category == null)
                throw new NotFoundException($"Category with ID {id} not found");

            return category;
        }

        public void Delete(int id)
        {
            Func<Category, bool> predicate = c => c.Id == id;

            var category = _categories.FirstOrDefault(predicate);

            if (category == null)
                throw new NotFoundException($"Category with ID {id} not found");

            _categories.Remove(category);
        }

        public List<Category> Search(Func<Category, bool> predicate)
        {
            return _categories.Where(predicate).ToList();
        }

        public List<Category> SearchByName(string name)
        {
            return Search(c => c.Name != null &&
                               c.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
