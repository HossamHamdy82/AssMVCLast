using AssMVC.Interfaces;
using AssMVC.ViewModels;
using GymManagementSystem.ViewModels;
using MVC_project.Abstractions;
using MVC_project.Interfaces;
using MVC_project.Repositories;

namespace MVC_project.Services
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepo _planRepo;
        private readonly IMembershipRepo _membershipRepo;

        public PlanService(IPlanRepo planRepo, IMembershipRepo membershipRepo)
        {
            _planRepo = planRepo;
            _membershipRepo = membershipRepo;
        }
        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetTByIdAsync(id, false, ct);
            
            if (plan == null || !plan.IsActive)
            {
               return null;
            }
            var HasMembership = await _membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMembership)
            {
               return null;
            }
            var planView = new UpdatePlanViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                price = plan.Price,
                DurationDays = plan.DurationDays,
            };
            return planView;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepo.GetAllTsAsync(null, ct);
            var plansView = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
            return plansView;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetTByIdAsync(id, true, ct);
            if (plan == null || !plan.IsActive)
            {
                return false;
            }
            var HasMembership = await _membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMembership)
            {
               return false;
            }

            plan.Description = updatedPlan.Description;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.Price = updatedPlan.price;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepo.SaveUpdatesTAsync(ct);
            return result > 0;
        }

        public async Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetTByIdAsync(id, true, ct);
            if (plan == null)
            {
                return false;
            }
            var HasMembership = await _membershipRepo.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (HasMembership && plan.IsActive)
            {
                return false;
            }
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepo.SaveUpdatesTAsync(ct) > 0;
        }
    }
}
