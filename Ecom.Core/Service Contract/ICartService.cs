using Ecom.Core.Contracts.Cart;
using Ecom.Core.Abstractions;

namespace Ecom.Core.Service_Contract
{
    public interface ICartService
    {
        Task<CartResponse> GetAsync(string userId);
        Task<Result<CartResponse>> AddItemAsync(string userId, AddToCartRequest request);
        Task<Result<CartResponse>> UpdateItemAsync(string userId, int productId, UpdateCartItemRequest request);
        Task<Result<CartResponse>> RemoveItemAsync(string userId, int productId);
        Task ClearAsync(string userId);
    }
}
