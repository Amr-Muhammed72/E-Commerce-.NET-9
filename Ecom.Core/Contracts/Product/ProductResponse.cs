using Ecom.Core.Contracts.Photo;
using Ecom.Core.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Contracts.Product
{
    public record ProductResponse
    (
     string Name,
     string Description,
     decimal Price,
     List<PhotoResponse> Photos,
     string CategoryName
    );
}
