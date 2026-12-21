using gym_1.Context;
using gym_1.Entities;
using gym_1.Repositories.@interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace gym_1.Repositories.Classes
{
    public class membershipRepository :GenericRepository<MemberShip>, ImembershipRepository
    {
        private GymDbContext dbContext;
        public membershipRepository(GymDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<DateTime?> GetLastEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await dbContext.MemberShips.Where(m => m.memberId == memberId && m.EndDate > now).MaxAsync(m => (DateTime?)m.EndDate, ct);
        }

        public async Task<IEnumerable<MemberShip>> GetMembershipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? exp = null, CancellationToken ct = default)
        {
            return exp  is null ?
              await  dbContext.MemberShips.Include(m => m.member).Include(p => p.plan).ToListAsync(ct) :
              await  dbContext.MemberShips.Include(m => m.member).Include(p => p.plan).Where(exp).ToListAsync(ct);
        }
    }
}
