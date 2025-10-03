using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementationLayer.Exceptions
{
    public class RegistrationByIdNotFound(int id):NotFoundExceptionn($" The Id Of User {id} Not Found")
    {
    }
}
