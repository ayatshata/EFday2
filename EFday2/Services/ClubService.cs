using Microsoft.EntityFrameworkCore;

public class ClubService
{
    private readonly AppDbContext _context;

    public ClubService(AppDbContext context)
    {
        _context = context;
    }

    public List<Club> GetAllClubsWithStudents()
    {
        return _context.Clubs
            .Include(c => c.StudentClubs)
                .ThenInclude(sc => sc.Student)
            .AsNoTracking()
            .ToList();
    }
}