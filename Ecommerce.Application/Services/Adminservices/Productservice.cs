using Ecommerce.Application.Contracts;
using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Services.Adminservices
{
    public class Productservice:IProductservice
    {
        private readonly IProductRepo repo;
        public Productservice(IProductRepo Repo)
        {
            repo = Repo;
        }
        public List<Product> GetAllProducts()
        {
            IQueryable<Product> allProducts = repo.GetAll();
            return allProducts.ToList();
        }
        public void CreateProduct(Product NewPro)
        {

            repo.Create(NewPro);
        }
        public Product GetProductById(int id)
        {
            return repo.GetById(id);
        }
        public void ClearChangeTracker()
        {
            repo.ClearChangeTracker();
        }
        public List<Product> GetProductsByCategory(string categoryName)
        {
            return repo.GetProductsByCategory(categoryName);
        }
        public void UpdateProduct(Product NewPro)
        {
            repo.Update(NewPro);
        }
        public void DeleteProduct(int id)
        {
            repo.Delete(id);
        }

        public int Save()
        {
            return repo.Save();
        }
    }
}
