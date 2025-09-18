
using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.ApplicationLayer
{
    public interface IorderItemRepository
    {
        void Add(OrderItem item);
        void AddRange(List<OrderItem> items);
        List<OrderItem> GetByOrderId(int orderId);
    }
}
