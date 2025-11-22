using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Club
{
    public int ClubId { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "nvarchar(24)")]
    public ClubType Type { get; set; }

    public ICollection<StudentClub> StudentClubs { get; set; } = new List<StudentClub>();
}
