using DomainLayer.Contract;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ServiceImplementationLayer.Specifications
{
    public abstract class BaseSpecification<TEntity, TKey> 
        : ISpecification<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {

        public Expression<Func<TEntity, bool>> Filteration {get; private set; }

        protected BaseSpecification(Expression<Func<TEntity,bool>> FilterationExpression)
        {
            Filteration = FilterationExpression;
        }



        public Expression<Func<TEntity, object>> OrderBy { get; private set; }

        public void AddOrderBy(Expression<Func<TEntity, object>> orderByExpression)
        {
            OrderBy = orderByExpression;
        }
        public Expression<Func<TEntity, object>> OrderByDescending { get; private set; }
        public void AddOrderByDescending(Expression<Func<TEntity, object>> orderByDescExpression)
        {
            OrderByDescending = orderByDescExpression;
        }
        public List<Expression<Func<TEntity, object>>> Includes { get; private set; } = [];
        protected void AddInclude(Expression<Func<TEntity, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }

        public int PageSize { get;  set; }

        public int Index { get;  set; }

        public bool IsPagingEnabled { get; private set; }
        protected void ApplyPaging(int index, int pageSize)
        {
            Index = index;
            PageSize = pageSize;
            IsPagingEnabled = true;
        }
    }
}
