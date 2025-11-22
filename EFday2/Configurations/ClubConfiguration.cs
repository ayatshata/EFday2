using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ClubConfiguration : IEntityTypeConfiguration<Club>
{
    public void Configure(EntityTypeBuilder<Club> builder)
    {
        builder.HasKey(c => c.ClubId);

        builder.Property(c => c.Name)
            .IsRequired();

        builder.HasIndex(c => c.Name)
            .IsUnique();

        builder.Property(c => c.Type)
            .HasConversion<string>() 
            .IsRequired();

        builder.HasMany(c => c.StudentClubs)
            .WithOne(sc => sc.Club)
            .HasForeignKey(sc => sc.ClubId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}