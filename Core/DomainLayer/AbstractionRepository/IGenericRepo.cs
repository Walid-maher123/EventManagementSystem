using DomainLayer.Contract;
using System.Threading.Tasks;
namespace DomainLayer.AbstractionRepository
{
    public interface IGenericRepo<TEntity,TKey> where TEntity : BaseEntity<TKey>
    {
        Task<IEnumerable<TEntity>> GetAllAsync(ISpecification<TEntity,TKey> specification,
            CancellationToken cancellationToken = default);

        Task<TEntity?> GetByIdAsync(ISpecification<TEntity, TKey> specification,
            CancellationToken cancellationToken = default);
        Task AddAsync(TEntity entity);

        Task DeleteAsync(TEntity entity);

        Task UpdateAsync(TEntity entity);

        Task<int> CountAsync(ISpecification<TEntity, TKey> specification,
            CancellationToken cancellationToken = default);


    }
}
