using Ecom.Core.Contracts.Dashboard;
using Ecom.Core.Contracts.Order;
using Ecom.Core.Entities.Orders;

namespace Ecom.Core.Interfaces.Repositories
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<(IReadOnlyList<Order> Items, int TotalCount)> GetPagedAsync(OrderQuery query, string? userId = null);
        Task<Order?> GetDetailsAsync(int id, string? userId = null);
        Task<bool> HasReceivedProductAsync(string userId, int productId);
        Task<decimal> GetRevenueAsync();
        Task<Dictionary<string, int>> CountByStatusAsync();
        Task<IReadOnlyList<TopProductResponse>> GetTopProductsAsync(int take);
        Task<IReadOnlyList<MonthlySalesResponse>> GetMonthlySalesAsync(int months);
    }
}
