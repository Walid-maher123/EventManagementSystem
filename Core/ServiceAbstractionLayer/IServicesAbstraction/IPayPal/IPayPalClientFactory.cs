using PayPalCheckoutSdk.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstractionLayer.IServicesAbstraction.IPayPal
{
    public interface IPayPalClientFactory
    {
        PayPalHttpClient Create();
    }
}
