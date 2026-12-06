using AutoMapper;
using AutoMapper.Execution;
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

        public MemberService(IMemberRepository memberRepository,IMapper mapper)
        {
            _memberRepository = memberRepository;
           _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetMembersAsync(ct);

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

    }
}





