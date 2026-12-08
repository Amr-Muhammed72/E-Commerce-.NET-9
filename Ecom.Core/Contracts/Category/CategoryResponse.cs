using Ecom.Core.Contracts.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Contracts.Category
{
    public record CategoryResponse
    (
      string Name,
      string Description,
      List<ProductResponse> products 
    );
}
