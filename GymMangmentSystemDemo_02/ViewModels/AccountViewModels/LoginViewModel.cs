using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystemDemo_02.ViewModels.AccountViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage ="Email is Required")]
        [EmailAddress(ErrorMessage ="Mudt be a Valid Email ")]
        public string Email { get; set; } = default!;
        [Required(ErrorMessage ="Password is Required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = default!;
        [Display(Name ="Remember Me")]
        public bool RememberMe { get; set; } 

    }
}
