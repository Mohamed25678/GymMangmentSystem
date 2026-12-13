namespace GymMangmentSystemDemo_02.Entites
{
    public class MemberShip:BaseEntity
    {
        public DateTime EndDate { get; set; }

        public DateTime StartDate { get; set; }
        public Member Member { get; set; } = null!;
        public int MemberId { get; set; }
        public Plan Plan { get; set; } = default!;
        public int PlanId { get; set; }

        
        public string Status => StartDate > DateTime.UtcNow ? "UpComing" : EndDate > DateTime.Now ? "Active" : "Experid";
    }
}
