using Ecommerce.Application.Contracts;
using Ecommerce.Context;
using Microsoft.EntityFrameworkCore;
using Models.Ecommerce;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Infstructure.Repos.AdminServices
{
    public class OrderRepo :IOrderRepo
    {

        EcommerceContext _Context;
        public OrderRepo(EcommerceContext context)
        {
            _Context = context;
        }
        public IQueryable<Order> GetAllOrders()
        {
            return _Context.Orders
         .Include(o => o.User)
         .Include(o => o.OrderItems)
         .ThenInclude(oi => oi.Product)
         .IgnoreQueryFilters();  

        }
        public Order GetOrderById(int id)
        {
            return _Context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .IgnoreQueryFilters() 
                .FirstOrDefault(o => o.Id == id);
        }
        public IQueryable<Order> GetOrdersByUserId(int userid)
        {
            return _Context.Orders.Where(o => o.UserId == userid);

        }
        public void AddOrder(Order order)
        {
            _Context.Add(order);
            _Context.SaveChanges();
        }
        public void UpdateOrder(Order order)
        {
            _Context.Update(order);
            _Context.SaveChanges();
        }
        public void DeleteOrder(int id)
        {
            var order = _Context.Orders.Find(id);
            if (order != null)
            {
               
                _Context.Orders.Update(order);
                _Context.SaveChanges();
            }
        }
        public int Save()
        {
            var ents = _Context.ChangeTracker.Entries();
            return _Context.SaveChanges();
        }
       

        public void PlaceOrder(int userId)
        {
            var cart = _Context.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
                throw new Exception("Cart is empty!");

            var totalAmount = cart.CartItems.Sum(ci => ci.Product.Price * ci.Quantity);
            var totalItems = cart.CartItems.Sum(ci => ci.Quantity); 

            var order = new Order
            {
                UserId = userId,
                CreatedAt = DateTime.Now,
                TotalAmount = totalAmount,   
                TotalItems = totalItems,    
                OrderItems = new List<OrderItem>()
            };

            foreach (var item in cart.CartItems)
            {
                var orderItem = new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = item.Product.Price  
                };
                order.OrderItems.Add(orderItem);
            }

            _Context.Orders.Add(order);

           
            _Context.CartItems.RemoveRange(cart.CartItems);

            _Context.SaveChanges();
        }
        public IQueryable<Order> GetUserOrders(int userId)
        {
            return _Context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .IgnoreQueryFilters()
                .Where(o => o.UserId == userId);
        }


    }
}

