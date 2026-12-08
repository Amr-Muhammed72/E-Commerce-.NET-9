using Ecom.Core.Contracts.Photo;
using Ecom.Core.Entites;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Contracts.Product
{
    public record ProductRequest
    (
     string Name,
     string Description,
     decimal Price,
     IFormFileCollection Photos,
     int CategoryId 
    );
}
