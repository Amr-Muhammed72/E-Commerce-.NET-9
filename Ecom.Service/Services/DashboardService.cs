using Ecom.Core.Contracts.Dashboard;
using Ecom.Core.Entites.Authentication;
using Ecom.Core.Repository_Contract;
using Ecom.Core.Service_Contract;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Ecom.Service.Services
{
    public class DashboardService : IDashboardService
    {
        private const int LowStockThreshold = 5;

        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardService(IUnitOfWork unitOfWork, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
        }

        public async Task<DashboardResponse> GetAsync()
        {
            var lowStock = await _unitOfWork.Products.GetLowStockAsync(LowStockThreshold, 10);

            return new DashboardResponse(
                TotalUsers: await _userManager.Users.CountAsync(),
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
