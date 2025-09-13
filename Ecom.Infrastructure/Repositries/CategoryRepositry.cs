using Ecom.Core.Entites.Product;
using Ecom.Core.Repository_Contract;
using Ecom.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Infrastructure.Repositries
{
    public class CategoryRepositry : GenericRepositry<Category>, ICategoryRepositry
    {
        public CategoryRepositry(ApplicationDbContext context) : base(context)
        {
        }
    }
}
