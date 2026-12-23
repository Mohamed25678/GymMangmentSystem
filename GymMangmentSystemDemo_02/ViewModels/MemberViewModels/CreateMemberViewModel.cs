using GymMangmentSystemDemo_02.Entites.Enum;
using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystemDemo_02.ViewModels.MemberViewModels
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50,MinimumLength =2, ErrorMessage = "Name must be between 2 and 50 ")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name can only contain letters or spaces")]
        public string Name { get; set; } = default!;


        [Required(ErrorMessage = "Email is required")]
        [StringLength(100,ErrorMessage = "Email must be at max 100 characters")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "Phone is required")]
        [DataType(DataType.PhoneNumber)]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Invalid Phone Number")]

        public string Phone  { get; set; } = default!;


        [Required(ErrorMessage = "Date of Birth is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateOnly DateOfBirth { get; set; }


        [Required(ErrorMessage = "Gender is required")]
        [EnumDataType(typeof(Gender), ErrorMessage = "Invalid Gender")]

        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Building Number is required")]
        [Range(1,9000, ErrorMessage = "Building Number must be between 1 and 9000")]
        [Display(Name="Building N0.")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "city is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters or spaces")]

        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street is required")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 200 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street can only contain letters or spaces")]

        public string Street { get; set; } = default!;

        public string PhotoFile { get; set; } = default!;
        public string FileName { get; set; } = default!;





    }
}
