using DTOs.PayPalDTOs;
using Microsoft.Extensions.Options;
using PayPalCheckoutSdk.Orders;
using ServiceAbstractionLayer.IServicesAbstraction.IPayPal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementationLayer.ServicesImplementation.PayPal
{
    public class PaymentGateway : IPaymentGateway
    {
        private readonly IPayPalClientFactory _factory;
        private readonly PayPalOptionsDTO _opt;

        public PaymentGateway(IPayPalClientFactory factory, IOptions<PayPalOptionsDTO> opt)
        {
            _factory = factory;
            _opt = opt.Value;
        }

        public async Task<string> CreateOrderAsync(decimal amount, string currency, 
            string returnUrl, string cancelUrl, CancellationToken ct = default)
        {
            var req = new OrdersCreateRequest();
            req.Prefer("return=representation");
            req.RequestBody(new OrderRequest
            {
                CheckoutPaymentIntent = "CAPTURE",
                PurchaseUnits = new List<PurchaseUnitRequest>
            {
                new PurchaseUnitRequest
                {
                    AmountWithBreakdown = new AmountWithBreakdown
                    {
                        CurrencyCode = currency,
                        Value = amount.ToString("F2")
                    }
                }
            },
                ApplicationContext = new ApplicationContext
                {
                    ReturnUrl = returnUrl,
                    CancelUrl = cancelUrl
                }
            });

            var client = _factory.Create();
            var response = await client.Execute(req);
            var order = response.Result<Order>();
            var approval = order.Links.FirstOrDefault(l => l.Rel.Equals("approve", StringComparison.OrdinalIgnoreCase))?.Href;
            if (string.IsNullOrWhiteSpace(approval)) throw new InvalidOperationException("No approval link returned from PayPal.");
            return approval;
        }

        public async Task<(bool success, string captureId, string orderId)> CaptureOrderAsync(string orderId, CancellationToken ct = default)
        {
            var req = new OrdersCaptureRequest(orderId);
            req.Prefer("return=representation");
            req.RequestBody(new OrderActionRequest());

            var client = _factory.Create();
            var res = await client.Execute(req);
            var order = res.Result<Order>();

            var capture = order.PurchaseUnits?
                .SelectMany(u => u.Payments?.Captures ?? Enumerable.Empty<Capture>())
                .FirstOrDefault();

            var success = string.Equals(order.Status, "COMPLETED", StringComparison.OrdinalIgnoreCase)
                          || string.Equals(capture?.Status, "COMPLETED", StringComparison.OrdinalIgnoreCase);

            return (success, capture?.Id ?? string.Empty, order.Id);
        }
    }
}

