using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementationLayer.Exceptions
{
    public class CategoryByIdNotFoundException(int id) : NotFoundExceptionn($" The Id : {id} Not Found ")
    {
    }
}
