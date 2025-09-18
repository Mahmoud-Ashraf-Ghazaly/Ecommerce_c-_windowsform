using Autofac;
using Ecommerce.Application.Contracts;
using Ecommerce.Application.Services;
using Ecommerce.Application.Services.Adminservices;
using Ecommerce.Application.Services.Authservices;
using Ecommerce.Application.Services.customerservices;
using Ecommerce.Context;
using Ecommerce.Infstructure.Repos.AdminServices;
using Ecommerce.Infstructure.Repos.AuthRepo;
using Ecommerce.Infstructure.Repos.CustomerServices;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Presentaion
{
    public class Autofac
    {
        public static IContainer inject()
        {
            var builder = new ContainerBuilder();
            builder.RegisterType<Registerservice>().As<IRegisterservice>();
            builder.RegisterType<RegisterRepo>().As<IRegisterRepo>();
            builder.RegisterType<EcommerceContext>().AsSelf().InstancePerLifetimeScope();
            builder.RegisterType<Loginservice>().As<ILoginservice>();
            builder.RegisterType<LoginRepo>().As<ILoginRepo>();
            builder.RegisterType<Productservice>().As<IProductservice>();
            builder.RegisterType<ProductRepo>().As<IProductRepo>();
            builder.RegisterType<Categoryservice>().As<ICategoryservice>();
            builder.RegisterType<CategoryRepo>().As<ICategoryRepo>();
            builder.RegisterType<Orderservice>().As<IOrderservice>();
            builder.RegisterType<OrderRepo>().As<IOrderRepo>();
            builder.RegisterType<CartServices>().As<IcartServices>();
            builder.RegisterType<CartServicesRepo>().As<IcartRepo>();


            return builder.Build();
        }
    }
}
