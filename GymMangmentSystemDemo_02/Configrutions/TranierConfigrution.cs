using GymMangmentSystemDemo_02.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangmentSystemDemo_02.Configrutions
{
    public class TranierConfigrution : GymUserConfigrution<Tranier>,IEntityTypeConfiguration<Tranier>
    {
        public void Configure(EntityTypeBuilder<Tranier> builder)
        {
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("GETDATE()");
            base.Configure(builder);
        }
    }
}
