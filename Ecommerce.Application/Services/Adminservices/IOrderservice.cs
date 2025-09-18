using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Services.Adminservices
{
    public interface IOrderservice
    {
        public void PlaceOrder(int userId);
        public List<Order> GetUserOrders(int userId);
        public List<Order> GetAllOrders();

        public Order GetOrderById(int id);

        public List<Order> GetOrdersByUserId(int orderId);

        public void AddOrder(Order order);

        public void UpdateOrder(Order order);

        public void DeleteOrder(int id);
        public int Save();
    }
}
