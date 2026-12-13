using AutoMapper;
using GymMangmentSystemDemo_02.Entites;
using GymMangmentSystemDemo_02.Repositories.Contract;
using GymMangmentSystemDemo_02.Service.Contract;
using GymMangmentSystemDemo_02.ViewModels.MemberViewModels;
using GymMangmentSystemDemo_02.ViewModels.TranierViewModels;

namespace GymMangmentSystemDemo_02.Services
{
    public class TrainerService : ITranierService
    {
        private readonly IGenericRepository<Trainer> _trainerRepository;

        //private readonly ITrainerRepository _trainerRepository;

        private readonly ISessionRepository _sessionRepository;
        private readonly IMapper _mapper;

        public TrainerService(IGenericRepository<Trainer> trainerRepository,ISessionRepository sessionRepository,IMapper mapper)
        {
            
            _trainerRepository = trainerRepository;
            _sessionRepository = sessionRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTranierAsync(CancellationToken ct = default)
        {
            var trainers = await _trainerRepository.GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }


    
     

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerid, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerid, ct: ct);
            return trainer is null ? null : _mapper.Map<TrainerViewModel>(trainer);
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerid, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerid, ct: ct);
            return trainer is null ? null : _mapper.Map<TrainerToUpdateViewModel>(trainer);
        }

        public async Task<bool> UpdateTrainerDetailsAsync(int traiterid, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == traiterid, tracking: true, ct: ct);
            if (trainer is null) return false;

            if (await _trainerRepository.ANyASync(t => t.Email == model.Email && t.Id != traiterid, ct))
                return false;

            if(await _trainerRepository.ANyASync(t=>t.Phone==model.Phone&&t.Id!=traiterid,ct))
                return false;

            _mapper.Map(model, trainer);
            trainer.UpdatedAt = DateTime.UtcNow;

            return await _trainerRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteTrainerAsync(int trainerid, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefaultAsync(t => t.Id == trainerid, tracking: true, ct: ct);
            if(trainer is null) return false;

            if (await _sessionRepository.AnyAsync(s => s.TrainerId == trainerid, ct))
                return false;

            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow).AddYears(-16);
            if (!isOldEnough)
                return false;
            if (await _trainerRepository.ANyASync(t=>t.Email==model.Email,ct))
                return false;
            if (await _trainerRepository.ANyASync(t => t.Phone == model.Phone, ct))
                return false;

            var trainer = _mapper.Map<Trainer>(model);
            trainer.hireDate = DateTime.Now;
            return await _trainerRepository.AddAsync(trainer, ct) > 0;
        }
    }
}
