using GymMangmentSystemDemo_02.Entites.Enum;

namespace GymMangmentSystemDemo_02.Entites
{
    public class Tranier:GymUser
    {
 
        public DateTime hireDate { get; set; }
        public Specialtes Specialtes { get; set; }

        public ICollection<Session> Sessions { get; set; } = default!;

    }
}
