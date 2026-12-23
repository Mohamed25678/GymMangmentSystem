using GymMangmentSystemDemo_02.Entites;
using System.Linq.Expressions;

namespace GymMangmentSystemDemo_02.Repositories.Contract
{
    public interface ISessionRepository
    {
        Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default);
    }
}
