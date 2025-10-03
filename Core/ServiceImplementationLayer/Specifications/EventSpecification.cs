using DomainLayer.Models;
using DTOs.EventDTOs;

namespace ServiceImplementationLayer.Specifications
{
    public class EventSpecification :BaseSpecification<Event,int>
    {
        public EventSpecification(QueryParamEvent? queryParamEvent):
            base(p=>!(queryParamEvent!.OrganizerName!=null)||
            (p.Organizer.DisplayName==queryParamEvent.OrganizerName)&&
            (queryParamEvent.CategoryName!=null)
            ||(p.Category.Name==queryParamEvent.CategoryName) )
        {
            if ( queryParamEvent.orderBy !=null  &&  
                queryParamEvent.orderBy ==DTOs.EventDTOs.OrderBy.asc)
            {
                switch (queryParamEvent.SortBy?.ToLower())
                {
                    case "date":
                        AddOrderBy(p => p.DateTime);
                        break;
                    default:
                        AddOrderBy(p => p.Title);
                        break;
                }
            }
            else
            {
                switch (queryParamEvent.SortBy?.ToLower())
                {
                    case "date":
                        AddOrderByDescending(p => p.DateTime);
                        break;
                    default:
                        AddOrderByDescending(p => p.Title);
                        break;
                }
            }

            AddInclude(p => p.Category);
            AddInclude(p => p.Organizer);
            ApplyPaging(queryParamEvent.PageNumber,queryParamEvent.PageSize);
        }



        public EventSpecification(int id):
            base(p=>p.Id==id)
        {
            AddInclude(p => p.Category);
            AddInclude(p => p.Organizer);
        }
    }
}
