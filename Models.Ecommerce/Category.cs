using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Ecommerce
{
    public class Category : BaseModel<int>
    {
        public string Name { get; set; }
        public string ?Descripation { get; set; }
        public ICollection<Product> Products { get; set; }
    }

}
