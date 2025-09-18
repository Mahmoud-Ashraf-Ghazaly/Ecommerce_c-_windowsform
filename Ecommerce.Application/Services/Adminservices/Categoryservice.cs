using Ecommerce.Application.Contracts;
using Models.Ecommerce;
using System.Collections.Generic;
using System.Linq;

namespace Ecommerce.Application.Services.Adminservices
{
    public class Categoryservice : ICategoryservice
    {
        private readonly ICategoryRepo _categoryRepo;

        public Categoryservice(ICategoryRepo repo)
        {
            _categoryRepo = repo;
        }

        public List<Category> GetAllCategories()
        {
            return _categoryRepo.GetAll().ToList();
        }
        public Category GetCategoryById(int id)
        {
            return _categoryRepo.GetCategoryById(id);
        }

        public void CreateCategory(Category newCat)
        {
            _categoryRepo.Create(newCat);
        }

        public void UpdateCategory(Category category)
        {
            _categoryRepo.Update(category);
        }

        public void DeleteCategory(int id)
        {
            _categoryRepo.Delete(id);
        }

        public int Save()
        {
            return _categoryRepo.Save();
        }
    }
}
