using Ecom.Core.Contracts.Delivery;
using Ecom.Core.Common;

namespace Ecom.Core.Interfaces.Services
{
    public interface IDeliveryMethodService
    {
        Task<IReadOnlyList<DeliveryMethodResponse>> GetAllAsync();
        Task<Result<DeliveryMethodResponse>> GetByIdAsync(int id);
        Task<DeliveryMethodResponse> AddAsync(DeliveryMethodRequest request);
        Task<Result> UpdateAsync(int id, DeliveryMethodRequest request);
        Task<Result> DeleteAsync(int id);
    }
}
