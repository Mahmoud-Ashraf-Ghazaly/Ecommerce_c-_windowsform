using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Services.Adminservices
{
    public interface IProductservice
    {
        public List<Product> GetAllProducts();
        public void CreateProduct(Product NewProd);
        public void UpdateProduct(Product NewProd);
        public void DeleteProduct(int id);
        public void ClearChangeTracker();

        List<Product> GetProductsByCategory(string categoryName);
        Product GetProductById(int id);
        public int Save();
    }
}
