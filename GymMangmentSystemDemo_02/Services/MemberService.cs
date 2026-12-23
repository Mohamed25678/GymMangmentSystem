using AutoMapper;
using GymMangmentSystemDemo_02.Entites;
using GymMangmentSystemDemo_02.Repositories.Contract;
using GymMangmentSystemDemo_02.Repsitories;
using GymMangmentSystemDemo_02.Service.Contract;
using GymMangmentSystemDemo_02.ViewModels.MemberViewModels;

namespace GymMangmentSystemDemo_02.Services
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _memberShipRepository;
       

        public MemberService(IMemberRepository memberRepository,IMapper mapper,IMembershipRepository memberShipRepository)
        {
            _memberRepository = memberRepository;
           _mapper = mapper;
            _memberShipRepository = memberShipRepository;
           
        }

        public async Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);

           return _mapper.Map<IEnumerable<MemberViewModel>>(members);
           
        }
        public async Task<MemberDetailsViewModel?> GetMemberDetailsWithPlan(int id,CancellationToken ct = default)
        {
            var now = DateTime.UtcNow;
            var member = await _memberRepository.GetMemberByIdWithCurrentorUpcomingMembershipAsync(id, now, ct);
            if(member is null)
            {
                return null;
            }
       
            
            return _mapper.Map<MemberDetailsViewModel>(member);
        }

        private const string photoFolder = "MembersPicture";

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var isOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-16));

            if (!isOldEnough)
                return false;

            if (!await _memberRepository.ANyASync(m => m.Email == model.Email))
                return false;

            if (!await _memberRepository.ANyASync(m => m.Phone == model.Phone))
                return false;



            var members = _mapper.Map<Member>(model);

            var result = await _memberRepository.AddAsync(members,ct);
           
               
            return result > 0 ;
            
        }

        public async Task<UpdateMemberViewModel?> GetMemberToUpdate(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id);

            if (member is null)
                return null;
            return member is null?null: _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct);
            if (member is null)
                return false;

            if (await _memberRepository.ANyASync(m => m.Email == model.Email && m.Id != id))
                return false;

            if (await _memberRepository.ANyASync(m => m.Phone == model.Phone && m.Id != id))
                return false;
            _mapper.Map(model, member);
            member.UpdatedAt = DateTime.UtcNow;
            var result = await _memberRepository.UpdateAsync(ct);
            return result > 0;
        }

        public async Task<bool> RemoveMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m=> m .Id==id, true, ct);
            if (member is null)
                return false;

            if (await _memberShipRepository.ANyASync(ms => ms.MemberId == id && ms.EndDate > DateTime.Now, ct))
                return false;

            var result = await _memberRepository.DeleteAsync(member, ct);
            return result > 0;
            
        }
    }
}





