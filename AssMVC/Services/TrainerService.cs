using AutoMapper;
using MVC_project.Abstractions;
using MVC_project.Entities;
using MVC_project.Models.trainerViewModels;

namespace MVC_project.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepo _trainerRepo;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepo trainerRepo, IMapper mapper)
        {
            _trainerRepo = trainerRepo;
            _mapper = mapper;
        }

        public async Task<bool> CreateTrainerAsync(CreateViewModel model, CancellationToken ct = default)
        {
            var EmailExists = await _trainerRepo.AnyAsync(t => t.Email == model.Email, ct);
            if(EmailExists)
            {
                return false;
            }
            var PhoneExists = await _trainerRepo.AnyAsync(t => t.phoneNumber == model.PhoneNumber, ct);
            if(PhoneExists)
            {
                return false;
            }
            var trainer = _mapper.Map<Trainer>(model);
            trainer.HireDate = DateTime.Today;
            var result = await _trainerRepo.CreateTAsync(trainer, ct);
            return result > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetTByIdAsync(trainerId, true, ct);
            if (trainer == null)
                return false;

            if(await _trainerRepo.HasFutureSessionsAsync(trainerId, ct))
                return false;

            return await _trainerRepo.DeleteTAsync(trainer, ct) > 0;
        }

        public async Task<IEnumerable<IndexViewModel>> GetAllTrainersAsync(CancellationToken ct)
        {
            var trainers = await _trainerRepo.GetAllTsAsync(null, ct);
            return _mapper.Map<IEnumerable<IndexViewModel>>(trainers);
        }

        public async Task<DetailsViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct)
        {
            var trainer = await _trainerRepo.GetTByIdAsync(trainerId, false, ct);
            return _mapper.Map<DetailsViewModel?>(trainer);
        }

        public async Task<UpdateTrainerViewModel?> GetTrainerForUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetTByIdAsync(trainerId, false, ct);
            return _mapper.Map<UpdateTrainerViewModel?>(trainer);
        }

        public async Task<bool> UpdateTrainerAsync(int id, UpdateTrainerViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepo.GetTByIdAsync(id, true, ct);
            if (trainer == null)
            {
                return false;
            }

            var IsEmailExists = await _trainerRepo.AnyAsync(t => t.Id != id && t.Email == model.Email, ct);
            if (IsEmailExists)
            {
                return false;
            }

            var IsPhoneExists = await _trainerRepo.AnyAsync(t => t.Id != id && t.phoneNumber == model.PhoneNumber, ct);
            if (IsPhoneExists)
            {
                return false;
            }

            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.Now;
            return await _trainerRepo.SaveUpdatesTAsync(ct) > 0;
        }
    }
}
