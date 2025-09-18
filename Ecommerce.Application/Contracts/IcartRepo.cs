using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Contracts
{
  public interface IcartRepo
  {
      
      void AddToCart(int userId, int productId, int quantity);
      Cart GetCartByUser(int userId);
      void UpdateQuantity(int cartItemId, int quantity);
      void RemoveFromCart(int cartItemId);
      void ClearCart(int userId);
  }
}
