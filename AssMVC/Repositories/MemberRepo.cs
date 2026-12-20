using MVC_project.Abstractions;
using MVC_project.Entities;
using MVC_project.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using GymManagementSystem.Models;

namespace MVC_project.Repositories
{
    public class MemberRepo : GenericRepo<Member>, IMemberRepo
    {
        private readonly AppDBContext _context;
        public MemberRepo(AppDBContext context) : base(context)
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

        public async Task<string?> GetPhotoAsync(int Id, CancellationToken ct = default)
        {
            return await _context.Members.AsNoTracking().Where(M => M.Id == Id)
                                                        .Select(M => M.Photo)
                                                        .FirstOrDefaultAsync(ct);
        }
    }
}
