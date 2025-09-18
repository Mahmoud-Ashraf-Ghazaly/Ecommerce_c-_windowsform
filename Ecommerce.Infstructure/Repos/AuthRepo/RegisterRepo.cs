using Ecommerce.Application.Contracts;
using Ecommerce.Context;
using Models.Ecommerce;
using BCrypt.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Ecommerce.Infstructure.Repos.AuthRepo
{
    public class RegisterRepo: IRegisterRepo
    {
        private readonly EcommerceContext _context;
        public RegisterRepo(EcommerceContext c)
        {
            _context = c;
        }
        public void Register(User user)
        {
        
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public bool IsEmailExists(string email)
        {
            return _context.Users.Any(u => u.Email == email);
        }
     
    }
}
