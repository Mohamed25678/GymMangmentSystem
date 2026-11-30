using GymMangmentSystemDemo_02.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangmentSystemDemo_02.Configrutions
{
    public class SessionConfigrutions : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.ToTable(t =>
            {
                t.HasCheckConstraint("Session_CapacityCheck", "Capacity between 1 AND 25 ");
                t.HasCheckConstraint("Session_StartEndCheck", "EndDate>StartDate");
            });

            builder.HasOne(s => s.Tranier)
                .WithMany(t => t.Sessions)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
