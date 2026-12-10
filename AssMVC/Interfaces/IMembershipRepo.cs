using System.Linq.Expressions;
using GymManagementSystem.Models;
using MVC_project.Interfaces;

namespace MVC_project.Abstractions
{
    public interface IMembershipRepo : IGenericRepo<Membership>
    {
        Task<IEnumerable<Membership?>> GetMembershipsWithPlanAndMemberAsync(
            Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);

        Task<DateTime?> GetLatestEndDateAsync(int MemberId,DateTime dateTime, CancellationToken ct = default);
    }
}
