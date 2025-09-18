using Ecommerce.Application.Contracts;
using Microsoft.EntityFrameworkCore;
using Ecommerce.Context;
using Models.Ecommerce;


namespace Ecommerce.Infstructure.Repos.CustomerServices
{
   public class CartServicesRepo: IcartRepo
   {
       private readonly EcommerceContext _context;

        public CartServicesRepo(EcommerceContext context)
        {
            _context = context;
        }

        public void AddToCart(int userId, int productId, int quantity)
        {
            var cart = _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefault(c => c.UserId == userId);

            if (cart == null)
            {
                cart = new Cart
                {
                    UserId = userId,
                    CartItems = new List<CartItem>()
                };
                _context.Carts.Add(cart);
                _context.SaveChanges();
            }

            var cartItem = cart.CartItems
                .FirstOrDefault(ci => ci.ProductId == productId);

            if (cartItem == null)
            {
                cartItem = new CartItem
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity
                };
                _context.CartItems.Add(cartItem);
            }
            else
            {
                cartItem.Quantity += quantity;
                _context.CartItems.Update(cartItem);
            }
            var product = _context.Products.FirstOrDefault(p => p.Id == productId);
            if (product != null)
            {
                if (product.Unitstock >= quantity)
                {
                    product.Unitstock -= quantity;
                    _context.Products.Update(product);
                }
                else
                {
                    throw new Exception("Not enough stock available for this product.");
                }
            }

            _context.SaveChanges();
        }


        public Cart GetCartByUser(int userId)
       {
           return _context.Carts
               .Include(c => c.CartItems)
                   .ThenInclude(ci => ci.Product)
               .FirstOrDefault(c => c.UserId == userId);
       }

        public void ClearCart(int userId)
        {
            var cart = _context.Carts
                .Include(c => c.CartItems)
                .FirstOrDefault(c => c.UserId == userId);

            if (cart != null && cart.CartItems.Any())
            {
                foreach (var item in cart.CartItems)
                {
     
                    _context.CartItems.Update(item);
                }

                _context.SaveChanges();
            }
        }




        public void RemoveFromCart(int cartItemId)
        {
            var cartItem = _context.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);

            if (cartItem != null)
            {
       
                var product = _context.Products.FirstOrDefault(p => p.Id == cartItem.ProductId);
                if (product != null)
                {
                    product.Unitstock += cartItem.Quantity;
                    _context.Products.Update(product);
                }

               
                _context.CartItems.Remove(cartItem);

                _context.SaveChanges();
            }
        }



        public void UpdateQuantity(int cartItemId, int newQuantity)
        {
            var cartItem = _context.CartItems.FirstOrDefault(ci => ci.Id == cartItemId);

            if (cartItem != null)
            {
                var product = _context.Products.FirstOrDefault(p => p.Id == cartItem.ProductId);
                if (product != null)
                {
                  
                    int difference = newQuantity - cartItem.Quantity;

                    if (difference > 0)
                    {
                        if (product.Unitstock >= difference)
                        {
                            product.Unitstock -= difference;
                        }
                        else
                        {
                            throw new Exception("Not enough stock available for this product.");
                        }
                    }
           
                    else if (difference < 0)
                    {
                        product.Unitstock += Math.Abs(difference);
                    }

                    _context.Products.Update(product);
                }

                cartItem.Quantity = newQuantity;
                _context.CartItems.Update(cartItem);

                _context.SaveChanges();
            }
        }

    }
}
