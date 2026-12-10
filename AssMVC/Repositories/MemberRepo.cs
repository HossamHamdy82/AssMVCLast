using MVC_project.Abstractions;
using MVC_project.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using GymManagementSystem.Models;
using AssMVC.Data;

namespace MVC_project.Repositories
{
    public class MemberRepo : GenericRepo<Member>, IMemberRepo
    {
        private readonly GymDBContext _context;
        public MemberRepo(GymDBContext context) : base(context)
        {
            _context = context;
        }
        public async Task<Member?> GetMemberDetailsByIdWithMembershipAsync(int id, CancellationToken ct = default)
        {
            return await _context.Members.AsNoTracking().Include(m => m.Memberships
            .Where(ms => ms.EndDate > DateTime.Now)
            .OrderBy(ms => ms.StartDate).Take(1)).ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
        }
    }
}
