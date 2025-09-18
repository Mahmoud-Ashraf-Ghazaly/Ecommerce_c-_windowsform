
using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.ApplicationLayer
{
    public class OrderItemServies : IOrderItemServies
    {
        private readonly IorderItemRepository _orderItemRepository;

        public OrderItemServies(IorderItemRepository orderItemRepository)
        {
            _orderItemRepository = orderItemRepository;
        }

        public void AddOrderItem(OrderItem item)
        {
            _orderItemRepository.Add(item);
        }

        public void AddOrderItems(List<OrderItem> items)
        {
            _orderItemRepository.AddRange(items);
        }

        public List<OrderItem> GetOrderItemsByOrder(int orderId)
        {
            return _orderItemRepository.GetByOrderId(orderId);
        }
    }
}
