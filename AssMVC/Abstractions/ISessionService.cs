using MVC_project.Models.Session;

namespace MVC_project.Abstractions
{
    public interface ISessionService 
    {
        Task<IEnumerable<SessionsViewModel>> GetAllSessionsWithTrainersAsync(CancellationToken ct = default);
        Task<SessionDetailsViewModel> GetSessionDetailsByIdAsync(int sessionId, CancellationToken ct = default);
        Task<SessionsViewModel> GetSessionByIdAsync(int sessionId, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForSelectAsync(CancellationToken ct = default);
        Task<string> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);
        Task<string> EditSessionAsync(EditSessionViewModel model, CancellationToken ct = default);
        Task<string> DeleteSessionAsync(int id, CancellationToken ct);
    }
}
