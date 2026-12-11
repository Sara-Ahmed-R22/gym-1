using gym_1.Context;
using gym_1.Entities;
using gym_1.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace gym_1.Repositories.Classes
{
    public class memberRepository : IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public memberRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<member>> GetAllAsync(
            CancellationToken ct = default)
        {
            return await dbContext.Members
                .AsNoTracking()
                .ToListAsync(ct);
        }

        public async Task<member?> GetByIdAsync(int id ,CancellationToken ct = default)
        {
            return await dbContext.Members.FindAsync(id, ct);
        }
    }
}
