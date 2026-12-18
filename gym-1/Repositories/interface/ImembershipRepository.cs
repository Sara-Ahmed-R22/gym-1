using gym_1.Entities;
using System.Linq.Expressions;

namespace gym_1.Repositories.@interface
{
    public interface ImembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct = default);

    }
}
