using DomainLayer.Models;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Contract
{
    public interface ISpecification<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        Expression <Func<TEntity,bool>> Filteration { get; }

        List<Expression<Func<TEntity,object>>> Includes { get; }

        Expression<Func<TEntity,object>> OrderBy { get; }

        Expression<Func<TEntity,object>> OrderByDescending { get; }

        int PageSize { get; set; }

        int Index { get; set; }

        bool IsPagingEnabled { get;  } 

    }
}
