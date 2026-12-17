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

    public ICollection<Loan> Loans { get; set; } = [];

    [Required]
    public required string UserId { get; set; }

}
