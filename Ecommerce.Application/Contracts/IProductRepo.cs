using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Contracts
{
    public  interface IProductRepo
    {

        public IQueryable<Product> GetAll();
        public void Create(Product entity);
        public void Update(Product entity);
        Product GetById(int id);
        public void ClearChangeTracker();
        public void Delete(int id);
        List<Product> GetProductsByCategory(string categoryName);
        public int Save();
    }
}
