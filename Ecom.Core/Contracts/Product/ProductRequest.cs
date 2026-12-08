using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Contracts.Product
{
    public class ProductRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? OldPrice { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public bool IsActive { get; set; } = true;
        public IFormFileCollection? Photos { get; set; }
    }
}
