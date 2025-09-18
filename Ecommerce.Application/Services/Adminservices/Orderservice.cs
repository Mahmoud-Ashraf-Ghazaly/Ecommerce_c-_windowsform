using Ecommerce.Application.Contracts;
using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Services.Adminservices
{
    public class Orderservice:IOrderservice
    {
        public IOrderRepo _OrderReposirory;

        public Orderservice(IOrderRepo orderReposirory)
        {
            _OrderReposirory = orderReposirory;
        }

        public void PlaceOrder(int userId)
        {
            _OrderReposirory.PlaceOrder(userId);
        }
        public List<Order> GetUserOrders(int userId)
        {
            var list = _OrderReposirory.GetUserOrders(userId).ToList(); 
            return list;

        }
        public List<Order> GetAllOrders()
        {
            IQueryable<Order> allorders = _OrderReposirory.GetAllOrders();
            return allorders.ToList();
        }

        public Order GetOrderById(int id)
        {
            return _OrderReposirory.GetOrderById(id);
        }

        public List<Order> GetOrdersByUserId(int userid)
        {
            var orders= _OrderReposirory.GetOrdersByUserId(userid).ToList();
            return orders;

        }

        public void AddOrder(Order order)
        {
            _OrderReposirory.AddOrder(order);
        }

        public void UpdateOrder(Order order)
        {
            _OrderReposirory.UpdateOrder(order);
        }

        public void DeleteOrder(int id)
        {
            _OrderReposirory.DeleteOrder(id);
        }
        public int Save()
        {
           return _OrderReposirory.Save();
        }
    }
}

