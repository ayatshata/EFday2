using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class StudentClubConfiguration : IEntityTypeConfiguration<StudentClub>
{
    public void Configure(EntityTypeBuilder<StudentClub> builder)
    {
        builder.HasKey(sc => new { sc.StudentId, sc.ClubId });

        builder.HasOne(sc => sc.Student)
            .WithMany(s => s.StudentClubs)
            .HasForeignKey(sc => sc.StudentId);

        builder.HasOne(sc => sc.Club)
            .WithMany(c => c.StudentClubs)
            .HasForeignKey(sc => sc.ClubId);
    }
}