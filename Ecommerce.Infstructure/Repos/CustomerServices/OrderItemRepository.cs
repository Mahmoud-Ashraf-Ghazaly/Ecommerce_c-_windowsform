using E_Commerce.ApplicationLayer;
using Ecommerce.Context;
using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.InfrastructureLayer
{
    public class OrderItemRepository: IorderItemRepository
    {
        private readonly EcommerceContext _context;

        public OrderItemRepository(EcommerceContext context)
        {
            _context = context;
        }

        public void Add(OrderItem item)
        {
            _context.OrderItems.Add(item);
            _context.SaveChanges();
        }

        public void AddRange(List<OrderItem> items)
        {
            _context.OrderItems.AddRange(items);
            _context.SaveChanges();
        }

        public List<OrderItem> GetByOrderId(int orderId)
        {
            return _context.OrderItems
                           .Where(oi => oi.OrderId == orderId && !oi.IsDeleted)
                           .ToList();
        }


        public void Delete(int id)
        {
            var orderItem = _context.OrderItems.Find(id);
            if (orderItem != null)
            {
              
                _context.OrderItems.Update(orderItem);
                _context.SaveChanges();
            }
        }

        public void DeleteRange(List<int> ids)
        {
            var items = _context.OrderItems
                                .Where(oi => ids.Contains(oi.Id))
                                .ToList();

            foreach (var item in items)
            {
                item.IsDeleted = true; 
                _context.OrderItems.Update(item);
            }

            _context.SaveChanges();
        }


    }
}
