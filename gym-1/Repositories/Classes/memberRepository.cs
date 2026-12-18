using AutoMapper.Execution;
using gym_1.Context;
using gym_1.Entities;
using gym_1.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace gym_1.Repositories.Classes
{
    public class memberRepository : IMemberRepository
    {
        private readonly GymDbContext dbContext;

        public memberRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public Task<int> AddAsync(member entity, CancellationToken ct = default)
        {
            dbContext.Members.Add(entity);
            return SaveChangesAsync(ct);
        }

        public Task<bool> CheckEmailPhoneAsync(Expression<Func<member, bool>> exp, CancellationToken ct = default)
        {
            return dbContext.Members.AnyAsync(exp, ct);
        }

        public Task<int> DeleteAsync(member member, CancellationToken ct = default)
        {
           dbContext.Members.Remove(member);
            return SaveChangesAsync(ct);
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

        public async Task<member?> GetFirstOrDefault(Expression<Func<member, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Members.FirstOrDefaultAsync(exp, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveChangesAsync(ct);
        }

        private async Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            try
            {
                return await dbContext.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine (ex.Message);
                return 0;
            }
        }
    }
}
