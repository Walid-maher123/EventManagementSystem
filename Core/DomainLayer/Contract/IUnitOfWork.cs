using DomainLayer.AbstractionRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Contract
{
    public interface IUnitOfWork
    {
         Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

         IGenericRepo<TEntity, TKey> Repository<TEntity, TKey>()  where TEntity : BaseEntity<TKey>;
    }
}
