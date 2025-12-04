using Respellion.Traffic.Domain.Entities;

namespace Respellion.Traffic.Domain.Repositories
{
    public interface IRepository<T>
    {
        IAsyncEnumerable<T> FindAll();

        Task<T> InsertOne(T entity);
    }
}
