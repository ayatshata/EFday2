public class Student
{
    public int StudentId { get; set; }
    public string FullName { get; set; } = string.Empty;

    public ICollection<StudentClub> StudentClubs { get; set; } = new List<StudentClub>();
}
