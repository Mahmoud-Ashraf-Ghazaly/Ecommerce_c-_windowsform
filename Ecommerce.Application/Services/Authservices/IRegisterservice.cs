using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Services.Authservices
{
    public interface IRegisterservice
    {
        public void Registeration(User user);
        public bool IsEmailExists(string email);
        
    }
}
