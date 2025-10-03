using DomainLayer.Contract;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersistanceLayer.HelperClassesInPersistance
{
    public static class SpeecficationEvaluator<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        public static IQueryable<TEntity> CreateQuery(IQueryable<TEntity> inputQuery, 
             ISpecification<TEntity,TKey> specification)
        {
            var query = inputQuery;
            if (specification.Filteration != null)
            {
                query = query.Where(specification.Filteration);
            }
            if (specification.OrderBy != null)
            {
                query = query.OrderBy(specification.OrderBy);
            }
            else if (specification.OrderByDescending != null)
            {
                query = query.OrderByDescending(specification.OrderByDescending);
            }
            if (specification.IsPagingEnabled)
            {
                query = query.Skip((specification.Index-1)*specification.PageSize)
                    .Take(specification.PageSize);
            }
            if(specification.Includes != null)
            {
                foreach (var include in specification.Includes)
                {
                    query = query.Include(include);
                }
            }
            return query;
        }
    }
}
