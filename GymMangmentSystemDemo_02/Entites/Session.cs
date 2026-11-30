using GymMangmentSystemDemo_02.Entites.Enum;

namespace GymMangmentSystemDemo_02.Entites
{
    public class Session:BaseEntity
    {
        public string Description { get; set; } = default!;
        public int capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public Tranier Tranier { get; set; } = default!;
        public int TrainerId { get; set; } = default;
    }
}
