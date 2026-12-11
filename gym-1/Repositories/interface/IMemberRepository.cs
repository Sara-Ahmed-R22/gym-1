using gym_1.Entities;

namespace gym_1.Repositories.Interface
{
    public interface IMemberRepository
    {
        Task<IEnumerable<member>> GetAllAsync(
            CancellationToken ct = default);
        Task<member?> GetByIdAsync(int id, CancellationToken ct = default);

    }
}