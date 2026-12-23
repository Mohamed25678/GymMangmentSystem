using AutoMapper;
using GymMangmentSystemDemo_02.Entites;
using GymMangmentSystemDemo_02.Repositories.Contract;
using GymMangmentSystemDemo_02.Service.Contract;
using GymMangmentSystemDemo_02.ViewModels.MemberShipViewModels;

namespace GymMangmentSystemDemo_02.Services
{
    public class MemberShipService : IMembersShipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepositoriy _planRepositoriy;
        private readonly IMapper _mapper;

        public MemberShipService(IMembershipRepository membershipRepository,IMemberRepository memberRepository,IPlanRepositoriy planRepositoriy,IMapper mapper)
        {
            _membershipRepository = membershipRepository;
            _memberRepository = memberRepository;
            _planRepositoriy = planRepositoriy;
            _mapper = mapper;
        }

    

        public async Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipAsync(CancellationToken ct = default)
        {
            var memberShips = await _membershipRepository.GetAllMeberShipsWithPlanAsync(ct);
            return _mapper.Map < IEnumerable<MemberShipViewModel>>(memberShips);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepositoriy.GetAllAsync(p=>p.IsActive==true,ct);
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }
        public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken ct = default)
        {
            if (!await _memberRepository.ANyASync(m => m.Id == model.MemberId))
                return false;

            var plan = await _planRepositoriy.GetByIdAsync(model.PlanId, ct);

            if (plan is null || !plan.IsActive)
                return false;

            if (model.StartDate.Date < DateTime.Today)
                return false;

            var latestEndDate = await _membershipRepository.GetLatestMemberShipEndDate(model.MemberId, ct);
            if(latestEndDate.HasValue&& model.StartDate < latestEndDate)
            {
                model.StartDate = latestEndDate.Value;
            }

            var membershipToCreate = new MemberShip()
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = model.StartDate,
                EndDate = model.StartDate.AddDays(plan.DurationDays)
            };

            return await _membershipRepository.AddAsync(membershipToCreate, ct) > 0;


        }

        public async Task<bool> CancelMemberShipAsync(int id, CancellationToken ct = default)
        {
            var membership = await _membershipRepository.FirstOrDefaultAsync(ms => ms.Id == id && ms.EndDate > DateTime.UtcNow);

            if (membership is null)
                return false;

            if (membership.StartDate > DateTime.UtcNow)
               return await _membershipRepository.DeleteAsync(membership, ct) > 0;
            else
            {
                membership.EndDate = DateTime.UtcNow;
                membership.UpdatedAt = DateTime.UtcNow;

               return await _membershipRepository.UpdateAsync(ct) > 0;
            }


        }
    }
}
