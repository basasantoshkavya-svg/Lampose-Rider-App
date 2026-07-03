using Lampose_Rider.Models;

namespace Lampose_Rider.Services
{
    public interface IPaymentServices
    {
        Task<IList<PaymentViewModels>> Payments_ById(int PaymentId);
        Task<PaymentViewModels> Payments_ById_RIDER(int ReferenceId, int UserId, string ReferenceType);
        Task<bool> Payments_Add(PaymentViewModels PaymentVm);
    }
}
