using GymMangmentSystemDemo_02.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangmentSystemDemo_02.Configrutions
{
    public class MemberShipConfigrutions : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            builder.HasOne(Ms => Ms.Plan)
                .WithMany(p => p.pLanSupscription)
                .HasForeignKey(Ms => Ms.PlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(Ms => Ms.member)
    .WithMany(p => p.MemberSupscriptions)
    .HasForeignKey(Ms => Ms.MemberId)
    .OnDelete(DeleteBehavior.Restrict);

            builder.Ignore(x => x.Status);


        }
    }
}
