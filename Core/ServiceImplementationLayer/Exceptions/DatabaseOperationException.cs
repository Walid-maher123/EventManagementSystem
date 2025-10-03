using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementationLayer.Exceptions
{
    public class DatabaseOperationException(string message):Exception(message)
    {
    }
}
