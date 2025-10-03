using DomainLayer.AbstractionRepository;
using DomainLayer.Contract;
using DomainLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using PersistanceLayer.Contexts;
using PersistanceLayer.HelperClassesInPersistance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersistanceLayer.ImplementationRepository
{
    public class GenericRepo<TEntity, TKey> : IGenericRepo<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        private readonly EventDbContext _dbContext;

        public GenericRepo(EventDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity, TKey> specification,
            CancellationToken cancellationToken = default)
            => await SpeecficationEvaluator<TEntity,TKey>
            .CreateQuery(_dbContext.Set<TEntity>(),specification)
            .ToListAsync(cancellationToken);


        public async Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification, CancellationToken cancellationToken = default)
          =>await SpeecficationEvaluator<TEntity, TKey>
            .CreateQuery(_dbContext.Set<TEntity>(), specification)
            .FirstOrDefaultAsync(cancellationToken);

        public async Task AddAsync(TEntity entity)
              => await _dbContext.Set<TEntity>().AddAsync(entity);

        public async Task UpdateAsync(TEntity entity)
                 => _dbContext.Set<TEntity>().Update(entity);
            
        
        public async Task DeleteAsync(TEntity entity)
              => _dbContext.Set<TEntity>().Remove(entity);

        public async Task<int> CountAsync(ISpecification<TEntity, TKey> specification,
            CancellationToken cancellationToken = default)
           => await SpeecficationEvaluator<TEntity, TKey>
            .CreateQuery(_dbContext.Set<TEntity>(), specification)
            .CountAsync(cancellationToken);
    }
}
