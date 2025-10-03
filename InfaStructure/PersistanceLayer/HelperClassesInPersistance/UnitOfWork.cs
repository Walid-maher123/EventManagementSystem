using DomainLayer.AbstractionRepository;
using DomainLayer.Contract;
using DomainLayer.Models;
using PersistanceLayer.Contexts;
using PersistanceLayer.ImplementationRepository;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PersistanceLayer.HelperClassesInPersistance
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly EventDbContext _dbContext;
        private readonly Hashtable _repository;
        public UnitOfWork(EventDbContext dbContext)
        {
            _dbContext = dbContext;
            _repository = new Hashtable();
        }
        public IGenericRepo<TEntity, TKey> Repository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
           var type= typeof(TEntity).Name;
            if(!_repository.ContainsKey(type))
            {
                var Repository= new GenericRepo<TEntity, TKey>(_dbContext);
                _repository.Add(type, Repository);
            }
            return _repository[type] as IGenericRepo<TEntity, TKey>;
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
           =>  _dbContext.SaveChangesAsync(cancellationToken);
        
    }
}
