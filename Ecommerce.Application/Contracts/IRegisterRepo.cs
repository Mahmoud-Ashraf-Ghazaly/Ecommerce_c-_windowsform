using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Contracts
{
    public interface IRegisterRepo
    {
        public void Register(User user);
        public bool IsEmailExists(string email);
       
     
    }
}   
