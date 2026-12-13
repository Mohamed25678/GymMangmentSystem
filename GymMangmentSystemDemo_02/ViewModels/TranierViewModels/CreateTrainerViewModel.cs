using GymMangmentSystemDemo_02.Entites.Enum;
using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystemDemo_02.ViewModels.TranierViewModels
{
    public class CreateTrainerViewModel
    {
        [Required(ErrorMessage ="Name is required")]
        [StringLength(50,MinimumLength =2,ErrorMessage ="Name must betweenn 2 and 50")]
        [RegularExpression(@"^[a-zA-Z\s]+$",ErrorMessage ="Name can only contain letters and spaces")]
        public string Name { get; set; } = default!;
        [Required(ErrorMessage ="Email is required")]
        [StringLength(100,ErrorMessage ="Email can't be longer than 100 charcter")]
        [EmailAddress(ErrorMessage ="Invalid email format")]
        public string Email { get; set; } = default!;
        [Required(ErrorMessage = "Phone is required")]
        [RegularExpression(@"^(010|011|012|015)\d{8}$", ErrorMessage = "Phone number must be a valid Egyptian mobile format")]
        public string Phone { get; set; } = default!;
        
        [Required(ErrorMessage ="Date of birth is required")]
        [DataType(DataType.Date)]
        [Display(Name ="Date Of Birth")]

        public DateOnly DateOfBirth { get; set; }
        [Required(ErrorMessage ="Gender is required")]
        [EnumDataType(typeof(Gender),ErrorMessage ="Gender is required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Building Number is required")]
        [Range(1, 9000, ErrorMessage = "Building Number must be between 1 and 9000")]
        [Display(Name = "Building N0.")]
        public int BuildingNumber { get; set; }
        [Required(ErrorMessage = "city is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "City must be between 2 and 100 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City can only contain letters or spaces")]
        public string City { get; set; } = default!;

        [Required(ErrorMessage = "Street is required")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Street must be between 2 and 200 characters")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Street can only contain letters or spaces")]
        public string Street { get; set; } = default!;
        [Required(ErrorMessage ="Specialty is required")]
        [EnumDataType(typeof(Specialties),ErrorMessage ="Specialty is required")]
        [Display(Name ="Specialty")]
        public Specialties Specialties { get; set; }

    }
}
