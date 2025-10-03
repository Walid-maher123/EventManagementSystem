using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.EventDTOs
{
    public class PagenationOfEventDTO
    {
       
            public int TotalCount { get; set; }       
            public int PageSize { get; set; }         
            public int CurrentPage { get; set; }      
            public int TotalPages =>
                (int)Math.Ceiling((double)TotalCount / PageSize); 

            public IEnumerable<EventDTO> Events { get; set; } = new List<EventDTO>();
        

    }
}
