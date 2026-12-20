using MVC_project.Models;

namespace MVC_project.Abstractions
{
    public interface IAnalyticsService
    {
        Task<AnalyticsViewModel> GetAnalyticsAsync(CancellationToken cancellationToken = default);
    }
}
