using gym_1.Context;
using gym_1.Entities;
using gym_1.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace gym_1.Repositories.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext dbContext;

        public GenericRepository(GymDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            dbContext.Set<TEntity>().Add(entity);
            return SaveChangesAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AnyAsync (exp, ct);
        }

        public Task<int> DeleteAsync(TEntity member, CancellationToken ct = default)
        {
            dbContext.Set<TEntity>().Remove(member);
            return SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await dbContext.Set<TEntity>().FindAsync(id, ct);
        }

        public async Task<TEntity?> GetFirstOrDefault(Expression<Func<TEntity, bool>> exp, CancellationToken ct = default)
        {
           return await dbContext.Set<TEntity>().FirstOrDefaultAsync(exp, ct);    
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
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
