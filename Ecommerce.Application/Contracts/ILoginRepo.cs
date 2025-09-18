using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Contracts
{
    public interface ILoginRepo
    {
        public bool login(string email, string password);
        public  User CheckRole(string email);
    }
}
