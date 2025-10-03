using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstractionLayer.IServicesAbstraction.IPayPal
{
    public interface IPaymentService
    {
        Task<string> StartPaymentAsync(int userId, int eventId, decimal amount, CancellationToken ct = default);
        Task<bool> ConfirmPaymentAsync(string orderId, int userId, int eventId, CancellationToken ct = default);
    }
}

