using Ecom.Core.Contracts.Dashboard;

namespace Ecom.Core.Interfaces.Services
{
    public interface IDashboardService
    {
        Task<DashboardResponse> GetAsync();
    }
}
