using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Ecommerce
{
    public class Order : BaseModel<int>
    {
        public string Status { get; set; } = "Processing";

       
        public int UserId { get; set; }
        public decimal TotalAmount { get; set; }
        public int  TotalItems { get; set; }= 0;

      
        public User User { get; set; }
        public ICollection<OrderItem> OrderItems { get; set; }
    }

}
