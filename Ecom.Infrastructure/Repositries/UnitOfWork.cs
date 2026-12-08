using Ecom.Core.Repository_Contract;
using Ecom.Core.Services;
using Ecom.Infrastructure.Data;
using MapsterMapper;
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
        private readonly IImageManagementService _imageManagementService;
        private readonly IMapper _mapper;
        private IProductRepositry? _product;
        private IPhotoRepositry? _photo;
        private ICategoryRepositry? _category;
        public UnitOfWork(ApplicationDbContext context, IImageManagementService imageManagementService,IMapper mapper )
        {
            _context = context;
            _imageManagementService = imageManagementService;
            _mapper = mapper;

        }

        public IProductRepositry Products => _product??=new ProductRepositry(_context,_mapper,_imageManagementService);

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
