using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Contracts.Category
{
    public record CategoryRequest
    (
        string Name,
        string Description
    );
}
