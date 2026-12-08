using Ecom.Core.Contracts.Dashboard;
using Ecom.Core.Interfaces.Repositories;
using Ecom.Core.Interfaces.Services;

namespace Ecom.Service.Services
{
    public class DashboardService : IDashboardService
    {
        private const int LowStockThreshold = 5;

        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<DashboardResponse> GetAsync()
        {
            var lowStock = await _unitOfWork.Products.GetLowStockAsync(LowStockThreshold, 10);

            return new DashboardResponse(
                TotalUsers: await _unitOfWork.Users.CountAsync(),
                TotalProducts: await _unitOfWork.Products.CountAsync(p => p.IsActive),
                TotalOrders: await _unitOfWork.Orders.CountAsync(),
                TotalRevenue: await _unitOfWork.Orders.GetRevenueAsync(),
                OrdersByStatus: await _unitOfWork.Orders.CountByStatusAsync(),
                TopProducts: await _unitOfWork.Orders.GetTopProductsAsync(5),
                LowStockProducts: lowStock.Select(p => new LowStockProductResponse(p.Id, p.Name, p.Stock)).ToList(),
                MonthlySales: await _unitOfWork.Orders.GetMonthlySalesAsync(6));
        }
    }
}
