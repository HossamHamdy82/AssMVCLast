using AutoMapper;
using MVC_project.Abstractions;
using MVC_project.Entities;
using MVC_project.Models.Session;

namespace MVC_project.Services
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepo _sessionRepo;
        private readonly IMapper _mapper;
        private readonly ITrainerRepo _trainerRepo;
        public SessionService(ISessionRepo sessionRepo, IMapper mapper, ITrainerRepo trainerRepo)
        {
            _sessionRepo = sessionRepo;
            _mapper = mapper;
            _trainerRepo = trainerRepo;
        }

        public async Task<string> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            var SessionTrainer = await _sessionRepo.GetAllTsAsync(s => s.TrainerId == model.TrainerId, ct);
            if(SessionTrainer is not null)
            {
                foreach (var trainer in SessionTrainer)
                {
                    if(model.StartDate >= trainer.StartTime && model.StartDate <= trainer.EndTime &&
                        model.EndDate >= trainer.StartTime && model.EndDate <= trainer.EndTime) // A trainer can only be assigned to one session at the same time. 
                    {
                         return "Cannot create session: Trainer is already assigned to a session at this time interval.";
                    }
                }
            }
            if(model.StartDate >= model.EndDate)
            {
                return "Cannot create session: Start date must be earlier than end date.";
            }
            var session = _mapper.Map<Session>(model);
            var result = await _sessionRepo.CreateTAsync(session, ct);
            if (result > 0)
            {
                return "Session Added Successfully";
            }
            return "Failed to create session";
        }

        public async Task<string> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetTByIdAsync(id, true, ct);
            if (session is null)
                return "Session not found";

            if(session.Status == "Completed" || session.Status == "Upcoming")
            {
                var result = await _sessionRepo.DeleteTAsync(session, ct);
                if(result > 0)
                {
                    return "Session deleted successfully";
                }
                else
                {
                    return "Failed to delete session";
                }
            }
            return "Failed to delete session";
        }

        public async Task<string> EditSessionAsync(EditSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(model.Id, true, ct);
            if(session is null)
            {
                return "Session is not found";
            }
            if (session.StartTime <= DateTime.Now)
                return "Only upcoming sessions can be updated.";

            var SessionTrainer = await _sessionRepo.GetAllTsAsync(s => s.Id != model.Id && s.TrainerId == model.TrainerId &&
                                                                                           s.StartTime < model.EndDate &&
                                                                                           s.EndTime > model.StartDate, ct);
            if(SessionTrainer.Any())
            {
                return "Cannot Update session: Trainer is already assigned to another session at this time interval.";
            }

            if (model.StartDate >= model.EndDate)
            {
                return "Cannot Update session: Start date must be earlier than end date.";
            }
           
            session.Description = model.Description.Trim();
            session.TrainerId = model.TrainerId;
            session.StartTime = model.StartDate;
            session.EndTime = model.EndDate;
            session.UpdatedAt = DateTime.Now;
            var result = await _sessionRepo.SaveUpdatesTAsync(ct);
            if (result > 0)
            {
                return "Session Updated Successfully";
            }
            return "Failed to update session";
        }

        public async Task<IEnumerable<SessionsViewModel>> GetAllSessionsWithTrainersAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepo.GetAllSessionsWithTrainersAsync(ct);
            return _mapper.Map<IEnumerable<SessionsViewModel>>(sessions);
        }

        public async Task<SessionsViewModel> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(sessionId, false, ct);
            return _mapper.Map<SessionsViewModel>(session);
        }

        public async Task<SessionDetailsViewModel> GetSessionDetailsByIdAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(sessionId,false, ct);
            return _mapper.Map<SessionDetailsViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForSelectAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllTsAsync(null,ct);
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }

        
    }
}
