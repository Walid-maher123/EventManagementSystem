using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstractionLayer.IServicesAbstraction.IPayPal
{
    public interface IPaymentGateway
    {
         Task<string> CreateOrderAsync(decimal amount, string currency, string returnUrl
             , string cancelUrl, CancellationToken ct = default);
        Task<(bool success, string captureId, string orderId)>
            CaptureOrderAsync(string orderId, CancellationToken ct = default);
    }
}
