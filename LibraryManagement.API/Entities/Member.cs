using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.API.Entities;

public class Member
{
    public int Id { get; set; }

    [MaxLength(50)]
    public required string FirstName { get; set; }

    [MaxLength(50)]
    public required string LastName { get; set; }

    public bool IsActive { get; set; }

    public ICollection<Loans> Loans { get; set; } = [];

}
