using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.RegistrationDTOs
{
    public class CreateRegisterDTO
    {

       public  int UserId { get; set; }

        public int EventId { get; set; }

        public PaymentStatus PaymentStatus { get; set; } 

    }
}
