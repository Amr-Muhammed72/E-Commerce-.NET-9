using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Contracts.Photo
{
    public record PhotoRequest
    (
        string ImageName,
        int ProductId
    );
}
