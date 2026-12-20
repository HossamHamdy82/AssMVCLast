using GymManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using MVC_project.Abstractions;
using MVC_project.Entities;

namespace MVC_project.Repositories
{
    public class TrainerRepo : GenericRepo<Trainer>, ITrainerRepo
    {
        private readonly AppDBContext _context;

        public TrainerRepo(AppDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> HasFutureSessionsAsync(int trainerId, CancellationToken ct = default)
        {
            return await _context.Sessions.AnyAsync(s => s.TrainerId == trainerId && s.StartTime > DateTime.Now, ct);
        }
    }
}
