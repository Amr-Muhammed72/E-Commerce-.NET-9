using Ecom.Core.Contracts.Product;
using Ecom.Core.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Repository_Contract
{
    public interface IProductRepositry:IGenericRepositry<Product>
    {
         Task<bool> AddProductAsync(ProductRequest product);
         Task<bool> DeleteProductWithImagesAsync(int id);
    }
}
