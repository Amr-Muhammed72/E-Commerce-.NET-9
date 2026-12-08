namespace Ecom.Core.Contracts.Dashboard
{
    public record DashboardResponse(
        int TotalUsers,
        int TotalProducts,
        int TotalOrders,
        decimal TotalRevenue,
        Dictionary<string, int> OrdersByStatus,
        IReadOnlyList<TopProductResponse> TopProducts,
        IReadOnlyList<LowStockProductResponse> LowStockProducts,
        IReadOnlyList<MonthlySalesResponse> MonthlySales);

    public record TopProductResponse(int ProductId, string Name, int QuantitySold, decimal Revenue);

    public record LowStockProductResponse(int ProductId, string Name, int Stock);

    public record MonthlySalesResponse(int Year, int Month, int Orders, decimal Revenue);
}
