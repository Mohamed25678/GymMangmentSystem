namespace GymMangmentSystemDemo_02.Entites
{
    public class Member:GymUser
    {
        public string? photo{get; set; }


        public ICollection<MemberShip> MemberSupscriptions { get; set; } = default!;
    }
}
