
using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.ApplicationLayer
{
    public interface IOrderItemServies
    {
        void AddOrderItem(OrderItem item);
        void AddOrderItems(List<OrderItem> items);
        List<OrderItem> GetOrderItemsByOrder(int orderId);
    }
}
