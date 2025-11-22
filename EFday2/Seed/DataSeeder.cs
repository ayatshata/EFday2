public static class DataSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (!context.Clubs.Any())
        {
            var club1 = new Club { Name = "Chess Club", Type = ClubType.Art };
            var club2 = new Club { Name = "Football Club", Type = ClubType.Sports };

            var student1 = new Student { FullName = "Ayat Ali" };
            var student2 = new Student { FullName = "Ali Ahmed" };

            context.Clubs.AddRange(club1, club2);
            context.Students.AddRange(student1, student2);

            context.StudentClubs.AddRange(
                new StudentClub { Student = student1, Club = club1 },
                new StudentClub { Student = student2, Club = club2 },
                new StudentClub { Student = student1, Club = club2 }
            );

            context.SaveChanges();
        }
    }
}