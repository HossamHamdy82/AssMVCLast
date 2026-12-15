using MVC_project.Models;

namespace MVC_project.Abstractions
{
    public interface IMembershipService 
    {
        Task<IEnumerable<MembershipViewModel>> GetMembershipsAsync(CancellationToken ct = default);
        Task<IEnumerable<PlanSelectViewModel>> GetPlansForSelectAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectViewModel>> GetMembersForSelectAsync(CancellationToken ct = default);
        Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default);
        Task<bool> CancelMemberShipAsync(int memberShipId, CancellationToken ct = default);
    }
}
