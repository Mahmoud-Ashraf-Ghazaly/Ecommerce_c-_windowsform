using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Ecommerce
{
    public class Product : BaseModel<int>
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string? Image { get; set; }
        public string? Descripation { get; set; }

        public int Unitstock { get; set; } = 0;
        
        public int CategoryId { get; set; }
        public  Category Category { get; set; }
        public  ICollection<CartItem> CartItems { get; set; }
        public  ICollection<OrderItem> OrderItems { get; set; }
    }

}
