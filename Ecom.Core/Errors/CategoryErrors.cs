using Microsoft.AspNetCore.Http;

namespace Ecom.Core.Errors
{
    public static class CategoryErrors
    {
        public static readonly Error NotFound = new("Category.NotFound", "Category not found.", StatusCodes.Status404NotFound);
        public static readonly Error Duplicated = new("Category.Duplicated", "Another category with the same name already exists.", StatusCodes.Status409Conflict);
        public static readonly Error HasProducts = new("Category.HasProducts", "Category has products and cannot be deleted.", StatusCodes.Status409Conflict);
    }
}
