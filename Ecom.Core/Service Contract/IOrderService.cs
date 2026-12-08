using Ecom.Core.Contracts.Common;
using Ecom.Core.Contracts.Order;
using Ecom.Core.Abstractions;

namespace Ecom.Core.Service_Contract
{
    public interface IOrderService
    {
        Task<Result<OrderResponse>> CreateAsync(string userId, CreateOrderRequest request);
        Task<PagedResponse<OrderSummaryResponse>> GetUserOrdersAsync(string userId, OrderQuery query);
        Task<Result<OrderResponse>> GetUserOrderAsync(string userId, int id);
        Task<Result> CancelAsync(string userId, int id);
        Task<Result<OrderResponse>> PayAsync(string userId, int id, PayOrderRequest request);

        Task<PagedResponse<OrderSummaryResponse>> GetAllAsync(OrderQuery query);
        Task<Result<OrderResponse>> GetAsync(int id);
        Task<Result> UpdateStatusAsync(int id, UpdateOrderStatusRequest request);
    }
}
