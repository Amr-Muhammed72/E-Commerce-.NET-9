using Ecom.Core.Contracts.Dashboard;
using Ecom.Core.Contracts.Order;
using Ecom.Core.Entites.Orders;

namespace Ecom.Core.Repository_Contract
{
    public interface IOrderRepositry : IGenericRepositry<Order>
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
