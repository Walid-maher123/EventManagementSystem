using DTOs.PayPalDTOs;
using Microsoft.Extensions.Options;
using PayPalCheckoutSdk.Core;
using ServiceAbstractionLayer.IServicesAbstraction.IPayPal;
namespace ServiceImplementationLayer.ServicesImplementation.PayPal
{
    public class PayPalClientFactory : IPayPalClientFactory
    {
        private readonly PayPalOptionsDTO _opt;
        public PayPalClientFactory(IOptions<PayPalOptionsDTO> opt)
        { 
            _opt = opt.Value; 
        }
       
        public PayPalHttpClient Create()
        {
            PayPalEnvironment env = _opt.Environment.Equals("Live", StringComparison.OrdinalIgnoreCase)
                        ? new LiveEnvironment(_opt.ClientId, _opt.ClientSecret)
                        : new SandboxEnvironment(_opt.ClientId, _opt.ClientSecret);

            return new PayPalHttpClient(env);
        }
    }
}
