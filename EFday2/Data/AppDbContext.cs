using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Club> Clubs { get; set; }
    public DbSet<StudentClub> StudentClubs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    
        optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=EF;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;");
        base.OnConfiguring(optionsBuilder);
    }
    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<StudentClub>()
            .HasKey(sc => new { sc.StudentId, sc.ClubId });

        modelBuilder.Entity<StudentClub>()
            .HasOne(sc => sc.Student)
            .WithMany(s => s.StudentClubs)
            .HasForeignKey(sc => sc.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<StudentClub>()
            .HasOne(sc => sc.Club)
            .WithMany(c => c.StudentClubs)
            .HasForeignKey(sc => sc.ClubId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Club>()
            .HasIndex(c => c.Name)
            .IsUnique();
    }
}