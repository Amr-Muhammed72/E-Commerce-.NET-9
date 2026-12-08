using Ecom.Core.Entites;

namespace Ecom.Core.Repository_Contract
{
    public interface ICartRepositry : IGenericRepositry<Cart>
    {
        Task<Cart?> GetByUserIdAsync(string userId);
    }
}
