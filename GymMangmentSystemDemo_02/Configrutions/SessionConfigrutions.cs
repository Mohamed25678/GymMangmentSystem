using GymMangmentSystemDemo_02.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class SessionConfigrution
    : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder.HasOne(s => s.Tranier)
            .WithMany(t => t.Sessions)
            .HasForeignKey(s => s.TrainerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(s => s.Capacity)
            .IsRequired();

        builder.ToTable(t =>
        {
            t.HasCheckConstraint(
                "Session_CapacityCheck",
                "Capacity BETWEEN 1 AND 25");

            t.HasCheckConstraint(
                "Session_StartEndCheck",
                "EndDate > StartDate");
        });
    }
}