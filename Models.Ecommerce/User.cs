using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Ecommerce
{
    public class User : BaseModel<int>
    {
        public string Name { get; set; }

        [EmailAddress]
        public string Email { get; set; }

 
        public string Password { get; set; }

        public bool Role { get; set; } = false;
        public Cart Cart { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();

    }

}
