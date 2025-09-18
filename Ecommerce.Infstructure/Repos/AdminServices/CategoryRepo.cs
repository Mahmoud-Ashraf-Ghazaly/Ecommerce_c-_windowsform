using Ecommerce.Application.Contracts;
using Ecommerce.Context;
using Microsoft.EntityFrameworkCore;
using Models.Ecommerce;
using System.Linq;

namespace Ecommerce.Infstructure.Repos.AdminServices
{
    public class CategoryRepo : ICategoryRepo
    {
        private readonly EcommerceContext _context;

        public CategoryRepo(EcommerceContext context)
        {
            _context = context;
        }

        public IQueryable<Category> GetAll()
        {
            return _context.Categories.AsNoTracking();
        }

        public void Create(Category category)
        {
            _context.Categories.Add(category);
        }

        public void Update(Category category)
        {
            _context.Categories.Update(category);
        }
        public Category GetCategoryById(int id)
        {
            return _context.Categories.FirstOrDefault(c => c.Id == id);
        }
        public void Delete(int id)
        {
            var cat = _context.Categories.FirstOrDefault(x => x.Id == id);
            if (cat != null)
            {
                cat.IsDeleted = true;
                _context.Categories.Update(cat);
                _context.SaveChanges();
            }
        }

        public int Save()
        {
            return _context.SaveChanges();
        }
    }
}
