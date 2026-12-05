using gym_1.Context;
using gym_1.Entities;
using gym_1.Repositories.@interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace gym_1.Repositories.Classes
{
    public class membershipRepository : ImembershipRepository
    {
        public readonly GymDbContext dbContext;
         public membershipRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> expression, CancellationToken ct = default)
        {
            return dbContext.MemberShips.AnyAsync(expression, ct);  
        }
    }
}
