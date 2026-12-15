using AssMVC.ViewModels;
using GymManagementSystem.ViewModels;

namespace MVC_project.Abstractions
{
    public interface IPlanService
    {
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default); 
        Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default);
    }
}
