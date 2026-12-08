using Ecom.Core.Contracts.Dashboard;

namespace Ecom.Core.Service_Contract
{
    public interface IDashboardService
    {
        Task<DashboardResponse> GetAsync();
    }
}
