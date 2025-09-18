using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Contracts
{
    public interface IOrderRepo
    {
        public void PlaceOrder(int userId);
        public IQueryable<Order> GetUserOrders(int userId);
        public IQueryable<Order> GetAllOrders();


        public Order GetOrderById(int id);

        public IQueryable<Order> GetOrdersByUserId(int userid);

        public void AddOrder(Order order);

        public void UpdateOrder(Order order);

        public void DeleteOrder(int id);
        public int Save();
    }
}
