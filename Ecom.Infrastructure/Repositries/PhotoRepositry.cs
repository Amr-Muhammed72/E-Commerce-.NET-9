using Ecom.Core.Entites;
using Ecom.Core.Repository_Contract;
using Ecom.Infrastructure.Data;

namespace Ecom.Infrastructure.Repositries
{
    public class PhotoRepositry : GenericRepositry<Photo>, IPhotoRepositry
    {
        public PhotoRepositry(ApplicationDbContext context) : base(context)
        {
        }
    }
}
