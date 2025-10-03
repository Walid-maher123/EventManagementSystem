using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementationLayer.Exceptions
{
    public class EventByIdNotFoundException(int id) : NotFoundExceptionn($"Event with ID {id} not found.")
    {
    }
}
