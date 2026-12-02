
using GymMangmentSystemDemo_02.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangmentSystemDemo_02.Configrutions
{
    public class TranierConfigrution
        : GymUserConfigrution<Tranier>
    {
        public override void Configure(EntityTypeBuilder<Tranier> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.CreatedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");
        }
    }
}
