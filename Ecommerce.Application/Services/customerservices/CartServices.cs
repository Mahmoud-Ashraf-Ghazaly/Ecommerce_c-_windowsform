using Ecommerce.Application.Contracts;
using Ecommerce.Application.Services.customerservices;
using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Services
{
    public class CartServices : IcartServices
    {
        private readonly IcartRepo _cartRepo;

        public CartServices(IcartRepo cartRepo)
        {
            _cartRepo = cartRepo;
        }

        public void AddToCart(int userId, int productId, int quantity)
        {
            _cartRepo.AddToCart(userId, productId, quantity);
        }

        public Cart GetCartByUser(int userId)
        {
            return _cartRepo.GetCartByUser(userId);
        }

        public void ClearCart(int userId)
        {
            _cartRepo.ClearCart(userId);
        }

        public void RemoveFromCart(int cartItemId)
        {
            _cartRepo.RemoveFromCart(cartItemId);
        }

        public void UpdateQuantity(int cartItemId, int quantity)
        {
            _cartRepo.UpdateQuantity(cartItemId, quantity);
        }
    }
}

