using check_in.DTOs;

namespace check_in.Services
{
    public interface IPaymentClientService
    {
        Task<PaymentDto?> GetByPnrAsync(string pnr);
    }
}
