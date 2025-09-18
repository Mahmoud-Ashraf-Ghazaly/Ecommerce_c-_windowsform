using Ecommerce.Application.Contracts;
using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
 
namespace Ecommerce.Application.Services.Authservices
{
        public class Registerservice : IRegisterservice
        {
            private readonly IRegisterRepo _registerRepo;

            public Registerservice(IRegisterRepo registerRepo)
            {
                _registerRepo = registerRepo;
            }

            public void Registeration(User user)
            {
                
                if (_registerRepo.IsEmailExists(user.Email))
                {
                    throw new Exception("Email already exists.");
                }

                _registerRepo.Register(user);
        }

        public bool IsEmailExists(string email)
        {
            return _registerRepo.IsEmailExists(email);
        }
     

    }
}


