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
            if (!model.StartDate.HasValue || model.StartDate.Value <= DateTime.Now)
            {
                return "Session start date must be in the future.";
            }

            var startDate = model.StartDate.Value;
            if (startDate >= model.EndDate)
            {
                return "Session end date must be later than its start date.";
            }

            if (await _trainerRepo.GetTByIdAsync(model.TrainerId, false, ct) is null)
            {
                return "Please select a valid trainer.";
            }

            var conflictingSessions = await _sessionRepo.GetAllTsAsync(
                session => session.TrainerId == model.TrainerId &&
                           session.StartTime < model.EndDate &&
                           session.EndTime > startDate, ct);
            if (conflictingSessions.Any())
            {
                return "Trainer is already assigned to a session during that time.";
            }

            var session = _mapper.Map<Session>(model);
            var result = await _sessionRepo.CreateTAsync(session, ct);
            return result > 0 ? "Session Added Successfully" : "Failed to create session";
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
            if (session is null)
            {
                return "Session is not found";
            }
            if (session.StartTime <= DateTime.Now)
            {
                return "Only upcoming sessions can be updated.";
            }
            if (model.StartDate <= DateTime.Now)
            {
                return "Session start date must be in the future.";
            }
            if (model.StartDate >= model.EndDate)
            {
                return "Session end date must be later than its start date.";
            }
            if (await _trainerRepo.GetTByIdAsync(model.TrainerId, false, ct) is null)
            {
                return "Please select a valid trainer.";
            }

            var conflictingSessions = await _sessionRepo.GetAllTsAsync(
                other => other.Id != model.Id && other.TrainerId == model.TrainerId &&
                         other.StartTime < model.EndDate && other.EndTime > model.StartDate, ct);

            if (conflictingSessions?.Any() == true)
            {
                return "Trainer is already assigned to a session during that time.";
            }

            session.Description = model.Description.Trim();
            session.TrainerId = model.TrainerId;
            session.StartTime = model.StartDate;
            session.EndTime = model.EndDate;
            session.UpdatedAt = DateTime.Now;
            var result = await _sessionRepo.SaveUpdatesTAsync(ct);
            return result > 0 ? "Session Updated Successfully" : "Failed to update session";
        }

        public async Task<IEnumerable<SessionsViewModel>> GetAllSessionsWithTrainersAsync(CancellationToken ct = default)
        {
            var sessions = await _sessionRepo.GetAllSessionsWithTrainersAsync(ct);
            return _mapper.Map<IEnumerable<SessionsViewModel>>(sessions);
        }

        public async Task<SessionsViewModel?> GetSessionByIdAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(sessionId, false, ct);
            return session is null ? null : _mapper.Map<SessionsViewModel>(session);
        }

        public async Task<SessionDetailsViewModel?> GetSessionDetailsByIdAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(sessionId, false, ct);
            return session is null ? null : _mapper.Map<SessionDetailsViewModel>(session);
        }

        public async Task<EditSessionViewModel?> GetSessionForEditAsync(int sessionId, CancellationToken ct = default)
        {
            var session = await _sessionRepo.GetSessionWithTrainerAsync(sessionId, false, ct);
            return session is null ? null : _mapper.Map<EditSessionViewModel>(session);
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForSelectAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepo.GetAllTsAsync(null,ct);
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(trainers);
        }
    }
}
