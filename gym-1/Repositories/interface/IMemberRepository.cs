
using gym_1.Entities;
using System.Linq.Expressions;

namespace gym_1.Repositories.Interface
{
    public interface IMemberRepository
    {
        Task<IEnumerable<member>> GetAllAsync(
            CancellationToken ct = default);
        Task<member?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(member entity, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(member member, CancellationToken ct = default);


        Task<bool> CheckEmailPhoneAsync(Expression<Func<member, bool>> exp, CancellationToken ct = default);
        Task<member?> GetFirstOrDefault(Expression<Func<member, bool>> exp, CancellationToken ct = default);

    }
}