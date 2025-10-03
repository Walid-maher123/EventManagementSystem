using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTOs.EventDTOs
{
    public class QueryParamEvent
    {
         public string?  CategoryName { get; set; }= null;

        public string ? OrganizerName { get; set; }= null;


        public OrderBy orderBy { get; set; }= OrderBy.asc;

        public string SortBy { get; set; } = "Title";

        public string? Search { get; set; }= null;

        private int _pageNumber = 1;
        public int PageNumber
        {
            get => _pageNumber <= 0 ? 1 : _pageNumber; 
            set => _pageNumber = value;
        }

        private int _pageSize = 10;
        public int PageSize
        {
            get => _pageSize > 100 ? 100 : _pageSize; 
            set => _pageSize = value;
        }


    }
}
