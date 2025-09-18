using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecommerce.Dtos;

namespace Ecommerce.Application.Services.Adminservices
{
    public  interface ICategoryservice
    {
        public List<Category> GetAllCategories();
        public void CreateCategory(Category newCat);
        public Category GetCategoryById(int id);
        public void UpdateCategory(Category category);
        public void DeleteCategory(int id);
        public int Save();
    }
}
