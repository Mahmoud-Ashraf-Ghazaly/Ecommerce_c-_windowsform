using Ecommerce.Application.Contracts;
using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Services.Authservices
{
    
    public class Loginservice: ILoginservice
    {
        private readonly ILoginRepo _repo;
        public Loginservice(ILoginRepo r)
        {
            _repo = r;
        }
        public bool login(string email, string password)

        {
            return _repo.login(email, password);
        }
        public User CheckRole(string email)
        {
            return _repo.CheckRole(email);
        }
    }
}
