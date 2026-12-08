using Ecom.Core.Entities;
using Ecom.Core.Interfaces.Repositories;
using Ecom.Infrastructure.Data;

namespace Ecom.Infrastructure.Repositories
{
    public class PhotoRepository : GenericRepository<Photo>, IPhotoRepository
    {
        public PhotoRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
