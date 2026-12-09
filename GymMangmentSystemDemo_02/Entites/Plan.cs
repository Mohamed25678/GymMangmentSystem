using GymMangmentSystemDemo_02.Entites.Enum;
using System.ComponentModel.DataAnnotations;

namespace GymMangmentSystemDemo_02.Entites
{
    public class Plan:BaseEntity
    {
        public string Name { get; set; } = default!;
      
        public string Description { get; set; } = default!;

       
        public int DurationDays { get; set; }
       
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

   
        public ICollection<MemberShip> pLanSupscription { get; set; } = default!;
         

    }
}
