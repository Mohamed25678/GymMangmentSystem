using GymMangmentSystemDemo_02.Entites.Enum;

namespace GymMangmentSystemDemo_02.Entites
{
    public class Trainer:GymUser
    {

        
        
      
        public DateTime hireDate { get; set; }
        public Specialties Specialtes { get; set; }

        public ICollection<Session> Sessions { get; set; } = default!;

    }
}
