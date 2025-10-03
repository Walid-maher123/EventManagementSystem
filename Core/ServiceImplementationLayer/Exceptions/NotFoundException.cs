using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementationLayer.Exceptions
{
    public abstract class NotFoundExceptionn(string message) : Exception(message)
    {
    }
}
