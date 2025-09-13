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
    public class PhotoRepositry : GenericRepositry<Photo>, IPhotoRepositry
    {
        public PhotoRepositry(ApplicationDbContext context) : base(context)
        {
        }
    }
}
