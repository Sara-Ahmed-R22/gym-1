using gym_1.Entities;
using gym_1.Repositories.Interface;
using System.Linq.Expressions;

namespace gym_1.Repositories.@interface
{
    public interface ImembershipRepository : IGenericRepository<MemberShip>
    {
       Task<IEnumerable<MemberShip>> GetMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? exp=null, CancellationToken ct = default);
        Task<DateTime?> GetLastEndDateAsync(int memberId,DateTime now, CancellationToken ct = default);
    }
}
