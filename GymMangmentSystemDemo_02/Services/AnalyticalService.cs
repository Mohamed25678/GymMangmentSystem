using GymMangmentSystemDemo_02.Entites;
using GymMangmentSystemDemo_02.Repositories.Contract;
using GymMangmentSystemDemo_02.Service.Contract;
using GymMangmentSystemDemo_02.ViewModels.AnalyticViewModels;

namespace GymMangmentSystemDemo_02.Services
{
    public class AnalyticalService : IAnalyticalService
    {
        private readonly IGenericRepository<Member> _memberRepository;
        private readonly IGenericRepository<Trainer> _trainerRepository;
        private readonly IGenericRepository<Session> _sessionRepository;
        private readonly IPlanRepositoriy _planRepositoriy;

        public AnalyticalService(
            IGenericRepository<Member> memberRepository,
            IGenericRepository<Trainer>trainerRepository,
            IGenericRepository<Session>sessionRepository,
            IPlanRepositoriy planRepositoriy)
        {
            _memberRepository = memberRepository;
            _trainerRepository = trainerRepository;
           _sessionRepository = sessionRepository;
            _planRepositoriy = planRepositoriy;
        }

        public async Task<AnalyticsViewModel> GetAnalyticaAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var activePlans = await _planRepositoriy.GetAllAsync(p => p.IsActive == true, ct);

            return new AnalyticsViewModel()
            {
                TotalMembers = await _memberRepository.CountAsync(ct:ct),
                ActiveMembers = await _memberRepository.CountAsync(a => a.MemberSupscriptions.Any(ms => ms.StartDate <= now && ms.EndDate > now), ct),
                TotalTrainers=await _trainerRepository.CountAsync(ct:ct), 
                ActivePlans=activePlans.Count(),
                UpcomingSessions=await _sessionRepository.CountAsync(s=>s.StartDate>now,ct),
                OnGoingSessions=await _sessionRepository.CountAsync(s=>s.StartDate<=now&&s.EndDate>now,ct),
                CompletedSessions=await _sessionRepository.CountAsync(s=>s.EndDate<=now)
            };
        }
    }
}
