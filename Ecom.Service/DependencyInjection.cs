using Ecom.Core.Service_Contract;
using Ecom.Service.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Service
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServicesDependencyInjection(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProductService, ProductService>();
            
            return services;
        }
    }
}
