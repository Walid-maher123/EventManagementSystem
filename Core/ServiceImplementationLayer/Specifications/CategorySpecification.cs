using DomainLayer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementationLayer.Specifications
{
    public class CategorySpecification:BaseSpecification<Category,int>
    {
        public CategorySpecification(int id):base(p=>p.Id==id)
        {
            
        }
    }
}
