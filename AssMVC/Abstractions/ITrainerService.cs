using MVC_project.Models.trainerViewModels;

namespace MVC_project.Abstractions
{
    public interface ITrainerService
    {
        Task<IEnumerable<IndexViewModel>> GetAllTrainersAsync(CancellationToken ct);
        Task<DetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct);
        Task<bool> CreateTrainerAsync(CreateViewModel model, CancellationToken ct = default);   
        Task<UpdateTrainerViewModel?> GetTrainerForUpdateAsync(int trainerId, CancellationToken ct = default);
        Task<bool> UpdateTrainerAsync(int id,UpdateTrainerViewModel model, CancellationToken ct = default);
        Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct = default);
    }
}
