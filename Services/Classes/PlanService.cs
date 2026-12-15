using GymSystem_01.Entities;
using GymSystem_01.Repositories.Interfaces;
using GymSystem_01.Services.Interfaces;
using GymSystem_01.ViewModel.Plan;

namespace GymSystem_01.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanService(IPlanRepository planRepo, IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync(null);

            var planVM = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.IsActive
            });

            return planVM;

        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;
            
            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMembership) return null;

            EditPlanViewModel planVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };
            return planVM;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepo.GetPlanByIdAsync(id, ct);
            if(plan is null) return false;
            
            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if(HasMembership) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            return await planRepo.UdateAsync(ct) > 0;

        }

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var planDB = await planRepo.GetPlanByIdAsync(id);
            if (planDB is null || !planDB.IsActive) return false;
            
            var HasMembership = await membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMembership) return false;

            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateTime.Now;

            var result = await planRepo.UdateAsync(ct);

            if (result > 0) return true;
            return false;
            

        }
    }
}
