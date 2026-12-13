using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystemDemo_02.ViewModels.MemberShipViewModels
{
    public class CreateMemberShipViewModel
    {
        [Range(1,9000,ErrorMessage ="Plan Must be a valid Range")]
        public int PlanId { get; set; }
        [Range(1,9000,ErrorMessage ="Member must be in a valid Range")]
        [Display(Name ="Member")]
        public int MemberId { get; set; }
        [Required(ErrorMessage ="Start Date is Required")]
        [Display(Name ="Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
    }
}
