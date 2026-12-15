using MVC_project.Entities;
using System.Linq.Expressions;

namespace MVC_project.Abstractions
{
    public interface IGenericRepo<T>
    {
        Task<IEnumerable<T>> GetAllTsAsync(Expression<Func<T, bool>> ? predicate = null, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
        Task<T?> GetTByIdAsync(int id, bool isTracked, CancellationToken ct = default);
        Task<int> CreateTAsync(T Entity, CancellationToken ct = default);
        Task<int> SaveUpdatesTAsync(CancellationToken ct = default);
        Task<int> DeleteTAsync(T Entity, CancellationToken ct = default);
    }
}
