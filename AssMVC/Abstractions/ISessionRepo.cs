using MVC_project.Entities;

namespace MVC_project.Abstractions
{
    public interface ISessionRepo : IGenericRepo<Session>
    {
        Task<Session?> GetSessionWithTrainerAsync(int sessionId, bool trackChanges, CancellationToken ct = default);
        Task<IEnumerable<Session>> GetAllSessionsWithTrainersAsync(CancellationToken ct = default);
    }
}
