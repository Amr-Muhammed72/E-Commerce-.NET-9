using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Repository_Contract
{
    public interface IUnitOfWork:IDisposable
    {
        Task<int> CompleteAsync();
        public IProductRepositry Products { get;}
        public IPhotoRepositry Photos { get; }

        public ICategoryRepositry Categories { get; }


    }
}
