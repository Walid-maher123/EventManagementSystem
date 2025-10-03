using DomainLayer.Contract;
using DomainLayer.Models;
using DomainLayer.Models.Enums;
using DTOs.PayPalDTOs;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceAbstractionLayer.IServicesAbstraction.IPayPal;
using ServiceImplementationLayer.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementationLayer.ServicesImplementation.PayPal
{
    public class PaymentService:IPaymentService
    {
        private readonly IPaymentGateway _gateway;
        private readonly IUnitOfWork _uow;
        private readonly UserManager<User> _userManager;
        private readonly IOptions<PayPalOptionsDTO> _opt;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(IPaymentGateway gateway, IUnitOfWork uow, UserManager<User> userManager,
                              IOptions<PayPalOptionsDTO> opt, ILogger<PaymentService> logger)
        {
            _gateway = gateway;
            _uow = uow;
            _userManager = userManager;
            _opt = opt;
            _logger = logger;
        }

        public async Task<string> StartPaymentAsync(int userId, int eventId, decimal amount, CancellationToken ct = default)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null) throw new KeyNotFoundException("User not found");

            var ev = await _uow.Repository<Event, int>().GetByIdAsync(new EventSpecification(eventId));
            if (ev == null) throw new KeyNotFoundException("Event not found");
            if (!ev.PaymentRequired) throw new InvalidOperationException("This event does not require payment.");

           
            var approvalUrl = await _gateway.CreateOrderAsync(amount, _opt.Value.Currency, _opt.Value.ReturnUrl, _opt.Value.CancelUrl, ct);
            return approvalUrl;
        }

        public async Task<bool> ConfirmPaymentAsync(string orderId, int userId, int eventId, CancellationToken ct = default)
        {

            var (success, captureId, returnedOrderId) = await _gateway.CaptureOrderAsync(orderId, ct);
            if (!success) return false;

            
            var transaction = new PaymentTransaction
            {
                UserId = userId,
                EventId = eventId,
                Amount = 0m, 
                Status = PaymentStatus.Paid,
                TransactionDate = DateTime.UtcNow
            };
            await _uow.Repository<PaymentTransaction, int>().AddAsync(transaction);


            var reg = await _uow.Repository<Registration, int>().GetByIdAsync(new RegistrationSpecification(userId));
            if (reg == null)
            {
                reg = new Registration { UserId = userId, EventId = eventId, PaymentStatus = PaymentStatus.Paid };
                await _uow.Repository<Registration, int>().AddAsync(reg);
            }
            else
            {
                reg.PaymentStatus = PaymentStatus.Paid;
                await _uow.Repository<Registration, int>().UpdateAsync(reg); 
            }

            await _uow.SaveChangesAsync(ct);
            return true;
        }
    }
}
