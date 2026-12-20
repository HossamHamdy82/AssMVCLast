using System.Linq.Expressions;
using MVC_project.Entities;
using MVC_project.Models;

namespace MVC_project.Abstractions
{
    public interface IMembershipRepo : IGenericRepo<Membership>
    {
        Task<IEnumerable<Membership?>> GetMembershipsWithPlanAndMemberAsync(
            Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);

        Task<DateTime?> GetLatestEndDateAsync(int MemberId,DateTime dateTime, CancellationToken ct = default);
    }
}
