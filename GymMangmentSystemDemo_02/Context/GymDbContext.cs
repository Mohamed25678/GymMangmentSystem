using GymMangmentSystemDemo_02.Entites;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GymMangmentSystemDemo_02.Context
{
    public class GymDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=GymDbOnline;trusted_Connection=true;TrustserverCertificate=true");

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        public DbSet<Member> Members { get; set; }
        public DbSet<Tranier> Traniers { get; set; }
        public DbSet<Session>Sessions{get; set; }
        public DbSet<Plan>Plans{get; set; }
        public DbSet<MemberShip>memberShips{ get; set; }


    }
}
