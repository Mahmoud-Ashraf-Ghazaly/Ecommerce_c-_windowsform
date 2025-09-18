using Ecommerce.Application.Contracts;
using Ecommerce.Context;
using Microsoft.EntityFrameworkCore;
using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Infstructure.Repos.AdminServices
{
    public class ProductRepo:IProductRepo
    {
       EcommerceContext _context;
        public ProductRepo(EcommerceContext c)
        {
            _context = c;
        }
        public List<Product> GetProductsByCategory(string categoryName)
        {
            return _context.Products
                           .Where(p => p.Category.Name == categoryName)
                           .ToList();
        }
        public IQueryable<Product> GetAll()
        {
            return _context.Products
                  .AsNoTracking()
                  .Include(p => p.Category) 
                  .Where(p => !p.Category.IsDeleted);
        }
        public void Create(Product entity)
        {
            _context.Products.Add(entity);
        }
        public void Update(Product entity)
        {
            _context.Products.Update(entity);
        }
        public void Delete(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                product.IsDeleted = true;              
                _context.Products.Update(product);
                _context.SaveChanges();
            }
        }
        public int Save()
        {
            var ents = _context.ChangeTracker.Entries();
            return _context.SaveChanges();
        }
        public Product GetById(int id)
        {
            return _context.Products
                           .Include(p => p.Category)
                           .FirstOrDefault(p => p.Id == id);
        }
        public void ClearChangeTracker()
        {
            _context.ChangeTracker.Clear();
        }

    }
}
