using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Ecom.Core.ErrorHandle.Error;

namespace Ecom.Core.ErrorHandle;
public static class ProductError
{
    public static readonly Errors NotFoundProducts =
            new("Product.NotFoundProducts", "No products found.", StatusCodes.Status404NotFound);
    public static readonly Errors ProductAlreadyExists =
        new("Product.ProductAlreadyExists", "Product already exists.", StatusCodes.Status400BadRequest);
    
    public static readonly Errors ProductCreationFailed =
        new("Product.ProductCreationFailed", "Failed to create product.", StatusCodes.Status500InternalServerError);

    public static readonly Errors ProductUpdateFailed =
        new("Product.ProductUpdateFailed", "Failed to update product.", StatusCodes.Status500InternalServerError);
    public static readonly Errors ProductDeletionFailed =
        new("Product.ProductDeletionFailed", "Failed to delete product.", StatusCodes.Status500InternalServerError);
    
}
