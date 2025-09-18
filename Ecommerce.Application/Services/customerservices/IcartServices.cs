using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Services.customerservices
{
    public interface IcartServices
    {
        void AddToCart(int userId, int productId, int quantity);
        Cart GetCartByUser(int userId);
        void ClearCart(int userId);
        void RemoveFromCart(int cartItemId);
        void UpdateQuantity(int cartItemId, int quantity);
    }
}
