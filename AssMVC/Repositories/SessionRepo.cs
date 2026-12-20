using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using MVC_project.Abstractions;
using MVC_project.Entities;

namespace MVC_project.Repositories
{
    public class SessionRepo : GenericRepo<Session>, ISessionRepo
    {
        private readonly AppDBContext Context;
        public SessionRepo(AppDBContext context) : base(context)
        {
            Context = context;
        }
        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainersAsync(CancellationToken ct = default)
        {
            var sessions = await Context.Sessions.Include(s => s.Trainer).AsNoTracking().ToListAsync(ct);
            return sessions;
        }

        public async Task<Session?> GetSessionWithTrainerAsync(int sessionId, bool trackChanges, CancellationToken ct = default)
        {
            var session = trackChanges ?
                await Context.Sessions.Include(s => s.Trainer)
                                    .FirstOrDefaultAsync(s => s.Id == sessionId, ct) :
                await Context.Sessions.Include(s => s.Trainer)
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync(s => s.Id == sessionId, ct );
            return session;
        }
           
    }
   
}
