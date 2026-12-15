using GymSystem_01.Entities;
using System.Linq.Expressions;

namespace GymSystem_01.Repositories.Interfaces
{
    public interface IMembershipRepository : IGenericRepository<Membership> 
    {
        Task<IEnumerable<Membership>> GetAllMembershipWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? exp = null,CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now , CancellationToken ct = default);

    }
}
