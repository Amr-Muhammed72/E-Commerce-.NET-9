using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddCoreDependencyInjection(this IServiceCollection services, IConfiguration configuration)
        {
            return services;
        }
    }
}
