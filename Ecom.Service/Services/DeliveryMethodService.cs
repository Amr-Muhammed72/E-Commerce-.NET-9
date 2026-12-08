using Ecom.Core.Abstractions;
using Ecom.Core.Contracts.Delivery;
using Ecom.Core.Entites;
using Ecom.Core.ErrorHandle;
using Ecom.Core.Repository_Contract;
using Ecom.Core.Service_Contract;
using Mapster;

namespace Ecom.Service.Services
{
    public class DeliveryMethodService : IDeliveryMethodService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeliveryMethodService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<DeliveryMethodResponse>> GetAllAsync()
        {
            var methods = await _unitOfWork.DeliveryMethods.GetAllAsync();
            return methods.OrderBy(m => m.Price).Adapt<List<DeliveryMethodResponse>>();
        }

        public async Task<Result<DeliveryMethodResponse>> GetByIdAsync(int id)
        {
            var method = await _unitOfWork.DeliveryMethods.GetByIdAsync(id);
            return method is null ? DeliveryMethodErrors.NotFound : Result.Success(method.Adapt<DeliveryMethodResponse>());
        }

        public async Task<DeliveryMethodResponse> AddAsync(DeliveryMethodRequest request)
        {
            var method = request.Adapt<DeliveryMethod>();
            await _unitOfWork.DeliveryMethods.AddAsync(method);
            await _unitOfWork.CompleteAsync();

            return method.Adapt<DeliveryMethodResponse>();
        }

        public async Task<Result> UpdateAsync(int id, DeliveryMethodRequest request)
        {
            var method = await _unitOfWork.DeliveryMethods.GetByIdAsync(id);
            if (method is null)
                return Result.Failure(DeliveryMethodErrors.NotFound);

            request.Adapt(method);
            await _unitOfWork.CompleteAsync();

            return Result.Success();
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var method = await _unitOfWork.DeliveryMethods.GetByIdAsync(id);
            if (method is null)
                return Result.Failure(DeliveryMethodErrors.NotFound);

            if (await _unitOfWork.Orders.AnyAsync(o => o.DeliveryMethodId == id))
                return Result.Failure(DeliveryMethodErrors.InUse);

            _unitOfWork.DeliveryMethods.Delete(method);
            await _unitOfWork.CompleteAsync();

            return Result.Success();
        }
    }
}
