using Ecom.Core.Repository_Contract;
using Ecom.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Infrastructure.Repositries
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private IProductRepositry? _product;
        private IPhotoRepositry? _photo;
        private ICategoryRepositry? _category;
        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IProductRepositry Products => _product??=new ProductRepositry(_context);

        public IPhotoRepositry Photos => _photo??=new PhotoRepositry(_context);

        public ICategoryRepositry Categories => _category??=new CategoryRepositry(_context);

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
