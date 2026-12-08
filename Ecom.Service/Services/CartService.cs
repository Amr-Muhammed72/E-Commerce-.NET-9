using Ecom.Core.Abstractions;
using Ecom.Core.Contracts.Cart;
using Ecom.Core.Entites;
using Ecom.Core.ErrorHandle;
using Ecom.Core.Repository_Contract;
using Ecom.Core.Service_Contract;
using Mapster;

namespace Ecom.Service.Services
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CartService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<CartResponse> GetAsync(string userId)
        {
            var cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
            return ToResponse(cart);
        }

        public async Task<Result<CartResponse>> AddItemAsync(string userId, AddToCartRequest request)
        {
            var product = await _unitOfWork.Products.GetByIdAsync(request.ProductId);
            if (product is null || !product.IsActive)
                return ProductErrors.NotFound;

            var cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
            if (cart is null)
            {
                cart = new Cart { UserId = userId };
                await _unitOfWork.Carts.AddAsync(cart);
            }

            var item = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
            var quantity = (item?.Quantity ?? 0) + request.Quantity;

            if (quantity > product.Stock)
                return CartErrors.OutOfStock;

            if (item is null)
                cart.Items.Add(new CartItem { ProductId = product.Id, Quantity = quantity });
            else
                item.Quantity = quantity;

            await _unitOfWork.CompleteAsync();
            return Result.Success(await GetAsync(userId));
        }

        public async Task<Result<CartResponse>> UpdateItemAsync(string userId, int productId, UpdateCartItemRequest request)
        {
            var cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
            var item = cart?.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item is null)
                return CartErrors.ItemNotFound;

            if (request.Quantity > item.Product.Stock)
                return CartErrors.OutOfStock;

            item.Quantity = request.Quantity;
            await _unitOfWork.CompleteAsync();

            return Result.Success(ToResponse(cart));
        }

        public async Task<Result<CartResponse>> RemoveItemAsync(string userId, int productId)
        {
            var cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
            var item = cart?.Items.FirstOrDefault(i => i.ProductId == productId);
            if (item is null)
                return CartErrors.ItemNotFound;

            cart!.Items.Remove(item);
            await _unitOfWork.CompleteAsync();

            return Result.Success(ToResponse(cart));
        }

        public async Task ClearAsync(string userId)
        {
            var cart = await _unitOfWork.Carts.GetByUserIdAsync(userId);
            if (cart is null || cart.Items.Count == 0)
                return;

            cart.Items.Clear();
            await _unitOfWork.CompleteAsync();
        }

        private static CartResponse ToResponse(Cart? cart)
        {
            if (cart is null)
                return new CartResponse([], 0, 0);

            var items = cart.Items.Adapt<List<CartItemResponse>>();
            return new CartResponse(items, items.Sum(i => i.Quantity), items.Sum(i => i.LineTotal));
        }
    }
}
