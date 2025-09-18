using Ecommerce.Application.Contracts;
using Ecommerce.Context;
using Microsoft.EntityFrameworkCore.Infrastructure.Internal;
using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Infstructure.Repos.AuthRepo
{
    public class LoginRepo : ILoginRepo
    {
        private readonly EcommerceContext _context;
        public LoginRepo(EcommerceContext c)
        {
            _context = c;
        }
        public bool login(string email, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return false;
            return BCrypt.Net.BCrypt.Verify(password, user.Password);

        }
        public User CheckRole(string email)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            if (user == null) return null;
            return user;

        }



    }
}
