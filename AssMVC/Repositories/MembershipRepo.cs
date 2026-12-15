using AutoMapper;
using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using MVC_project.Abstractions;
using MVC_project.Entities;
using MVC_project.Models;
using System.Linq.Expressions;

namespace MVC_project.Repositories
{
    public class MembershipRepo : GenericRepo<Membership>, IMembershipRepo 
    {
        private readonly AppDBContext _Context;

        public MembershipRepo(AppDBContext dBContext) : base(dBContext)
        {
            _Context = dBContext;
        }

        public async Task<DateTime?> GetLatestEndDateAsync(int MemberId, DateTime dateTime, CancellationToken ct = default)
        {
            var latestMembership = await _Context.Memberships.AsNoTracking()
                                                      .Where(m => m.MemberId == MemberId && m.EndDate > dateTime)
                                                      .OrderByDescending(m => m.EndDate)
                                                      .FirstOrDefaultAsync(ct);
            return latestMembership?.EndDate;
        }

        public async Task<IEnumerable<Membership?>> GetMembershipsWithPlanAndMemberAsync(
            Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            IQueryable<Membership> query = _Context.Memberships.AsNoTracking()
                                                               .Include(m => m.Member)
                                                               .Include(m => m.Plan);
                
            if(predicate != null)
            {
                query = query.Where(predicate);
            }

            return await query.OrderBy(m => m.StartDate).ToListAsync(ct);
        }

        
    }
}
