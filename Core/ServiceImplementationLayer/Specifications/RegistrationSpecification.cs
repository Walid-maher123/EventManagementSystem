using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace ServiceImplementationLayer.Specifications
{
    public class RegistrationSpecification :BaseSpecification<Registration,int>
    {
        public RegistrationSpecification(int id) :base(p=>p.UserId==id)
        {
            AddInclude(r => r.Event);
        }
    }
}
