using GymSystem_01.Context;
using GymSystem_01.Entities;
using GymSystem_01.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymSystem_01.Repositories.Classes
{
    public class MembershipRepository : GenericRepository<Membership>, IMembershipRepository
    {
        private readonly GymDbContext dbContext;

        public MembershipRepository(GymDbContext dbContext) : base (dbContext)
        {
            this.dbContext = dbContext;
            
        }

        public async Task<IEnumerable<Membership>> GetAllMembershipWithMemberAndPlanAsync(Expression<Func<Membership, bool>>? exp, CancellationToken ct)
        {
            return exp is null ?
                await dbContext.Memberships.Include(M => M.Member).Include(P => P.Plan).ToListAsync(ct)
                :
                await dbContext.Memberships.Include(M => M.Member).Include(P => P.Plan).Where(exp).ToListAsync(ct);
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
            return await dbContext.Memberships.Where(M => M.MemberId == memberId && M.EndDate > now).MaxAsync(M =>(DateTime?) M.EndDate, ct);

        }
    }
}
