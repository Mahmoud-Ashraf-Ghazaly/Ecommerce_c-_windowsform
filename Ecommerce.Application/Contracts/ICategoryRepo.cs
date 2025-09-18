using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Contracts
{
    public  interface ICategoryRepo
    {
        public IQueryable<Category> GetAll();
        public void Create(Category category);
        public void Update(Category category);
        public void Delete(int id);
        public Category GetCategoryById(int id);

        public int Save();
    }
}
