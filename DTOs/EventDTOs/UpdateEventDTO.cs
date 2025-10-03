using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.EventDTOs
{
    public class UpdateEventDTO
    {
        [Required(ErrorMessage = " The Name IS Rquired")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "The length must be between 3 and 50 characters")]
        public string Title { get; set; } = null!;
        [Required(ErrorMessage = " The Description IS Rquired")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "The length must be between 3 and 50 characters")]
        public string Description { get; set; } = null!;
        [DataType(DataType.DateTime)]
        public DateTime DateTime { get; set; }
        [Required(ErrorMessage = " The Location IS Rquired")]
        [StringLength(100, MinimumLength = 5, ErrorMessage = "The length must be between 5 and 100 characters")]
        public string Location { get; set; } = null!;
        [Required(ErrorMessage = " The MaxAttendees IS Rquired")]
        [Range(1, 1000, ErrorMessage = "MaxAttendees must be between 1 and 1000")]
        public int MaxAttendees { get; set; }
        public string Status { get; set; } = null!;
        public bool PaymentRequired { get; set; }
        public int CategoryId { get; set; }
    }
}
