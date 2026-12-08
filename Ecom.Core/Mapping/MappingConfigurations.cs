using Ecom.Core.Contracts.Category;
using Ecom.Core.Contracts.Photo;
using Ecom.Core.Contracts.Product;
using Ecom.Core.Entites;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Mapping
{
    public class MappingConfigurations : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Product, ProductResponse>()
                .Map(d => d.CategoryName, s => s.Category.Name)
                .Map(d => d.Photos, s => s.Photos.Adapt<List<PhotoResponse>>());


            config.NewConfig<ProductRequest, Product>()
                .Map(d => d.Name, s => s.Name)
                .Map(d => d.Description, s => s.Description)
                .Map(d => d.Price, s => s.Price)
                .Map(d => d.CategoryId, s => s.CategoryId)
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.Photos)
                .Ignore(dest => dest.Category);


            config.NewConfig<Category, CategoryResponse>()
                .Map(d => d.products, s => s.products.Adapt<List<ProductResponse>>());

        }
    }
}
