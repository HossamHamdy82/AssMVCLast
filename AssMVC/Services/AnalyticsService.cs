using MVC_project.Abstractions;
using MVC_project.Models;

namespace MVC_project.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IMemberRepo memberRepo;
        private readonly IPlanRepo planRepo;
        private readonly ITrainerRepo trainerRepo;
        private readonly ISessionRepo sessionRepo;

        public AnalyticsService(IMemberRepo memberRepo,IPlanRepo planRepo,ITrainerRepo trainerRepo,ISessionRepo sessionRepo)
        {
            this.memberRepo = memberRepo;
            this.planRepo = planRepo;
            this.trainerRepo = trainerRepo;
            this.sessionRepo = sessionRepo;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken ct = default)
        {
            return new AnalyticsViewModel() 
            {
                TotalMembers = await memberRepo.CountAsync(ct: ct),
                ActiveMembers = await memberRepo.CountAsync(m => m.Memberships.Any(ms => ms.StartDate < DateTime.Now
                                                                                && ms.EndDate > DateTime.Now), ct),
                NumberOfTrainers = await trainerRepo.CountAsync(ct: ct),
                UpcomingSessions = await sessionRepo.CountAsync(s => s.StartTime > DateTime.Now, ct),
                OngoingSessions = await sessionRepo.CountAsync(s => s.StartTime < DateTime.Now && s.EndTime > DateTime.Now, ct),
                CompletedSessions = await sessionRepo.CountAsync(s => s.EndTime < DateTime.Now, ct),
                ActivePlans = await planRepo.CountAsync(p => p.IsActive, ct)
            };
        }
    }
}
