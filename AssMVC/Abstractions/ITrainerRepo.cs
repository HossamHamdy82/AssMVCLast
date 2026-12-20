using MVC_project.Entities;

namespace MVC_project.Abstractions
{
    public interface ITrainerRepo : IGenericRepo<Trainer>
    {
        Task<bool> HasFutureSessionsAsync(int trainerId, CancellationToken ct = default);
    }
}
