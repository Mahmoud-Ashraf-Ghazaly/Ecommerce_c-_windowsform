using Ecommerce.Dtos;
using Mapster;
using Models.Ecommerce;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce.Application.Mapper
{
    public class MapsterConfig
    {
        public static void RegidterMapsterConfiguration()
        {
            TypeAdapterConfig<Category, CatogryDto>.NewConfig()
                .Map(dest => dest.Name, scr => scr.Name)
                .Map(dest => dest.Description, scr => scr.Descripation);
        }
    }
}
