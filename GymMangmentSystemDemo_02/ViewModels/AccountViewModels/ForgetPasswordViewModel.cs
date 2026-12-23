using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystemDemo_02.ViewModels.AccountViewModels
{
    public class ForgetPasswordViewModel
    {
        [Required(ErrorMessage = "Email is Required")]
        [EmailAddress(ErrorMessage = "Mudt be a Valid Email ")]
        public string Email { get; set; } = default!;
    }
}
