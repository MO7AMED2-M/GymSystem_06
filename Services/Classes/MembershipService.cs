using AutoMapper;
using GymSystem_01.Entities;
using GymSystem_01.Repositories.Interfaces;
using GymSystem_01.Services.Interfaces;
using GymSystem_01.ViewModel.MembershipViewModels;

namespace GymSystem_01.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IMembershipRepository membershipRepo;
        private readonly IMapper mapper;
        private readonly IGenericRepository<Member> memberRepo;
        private readonly IPlanRepository planRepo;

        public MembershipService(IMembershipRepository MembershipRepo, IMapper mapper, IGenericRepository<Member> memberRepo, IPlanRepository planRepo )
        {
            membershipRepo = MembershipRepo;
            this.mapper = mapper;
            this.memberRepo = memberRepo;
            this.planRepo = planRepo;
        }

        public async Task<bool> CancelMembershipAsync(int membershipId, CancellationToken ct = default)
        {
            var membership = await membershipRepo.GetFirstOrDefault(M => M.Id == membershipId && M.EndDate > DateTime.Now , ct);

            if (membership is null) return false;

            if(membership.StartDate > DateTime.Now)
            {
                return await membershipRepo.DeleteAsync(membership, ct) > 0;
            }
            else
            {
                membership.EndDate = DateTime.Now;
                membership.UpdatedAt = DateTime.Now;

                return await membershipRepo.UpdateAsync(ct) > 0;
            }
        }

        public async Task<bool> CreateMembershipAsync(CreateMembershipViewModel createMembership, CancellationToken ct = default)
        {
            if (!await memberRepo.AnyAsync(M => M.Id == createMembership.MemberId, ct)) return false;

            var plan = await planRepo.GetPlanByIdAsync(createMembership.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;

            var startDate = createMembership.StartDate ?? DateTime.Now;
            if (startDate.Date < DateTime.Now.Date)
                return false;

            var LatestEndDate = await membershipRepo.GetLatestEndDateAsync(createMembership.MemberId, DateTime.Now);
            if (LatestEndDate.HasValue && startDate < LatestEndDate.Value)
                startDate = LatestEndDate.Value;

            var membership = new Membership()
            {
                MemberId = createMembership.MemberId,
                PlanId = createMembership.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
            return await membershipRepo.AddAsync(membership, ct) > 0;

            

        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipAsync(CancellationToken ct = default)
        {
            var memberships = await membershipRepo.GetAllMembershipWithMemberAndPlanAsync(ct: ct);

            var memberShipViewModel = mapper.Map<IEnumerable<MembershipViewModel>>(memberships);

            return memberShipViewModel;
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);
            return mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync(P => P.IsActive == true , ct);
            return mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
    }
}
