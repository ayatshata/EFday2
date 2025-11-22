using System;

class Program
{
    static void Main(string[] args)
    {
        using var context = new AppDbContext();
        DataSeeder.Seed(context);

        var service = new ClubService(context);
        var clubs = service.GetAllClubsWithStudents();

        foreach (var club in clubs)
        {
            Console.WriteLine($"Club: {club.Name} ({club.Type})");
            foreach (var sc in club.StudentClubs)
            {
                Console.WriteLine($" - Student: {sc.Student.FullName}");
            }
        }
    }
}