using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.API.DTOs.Authors
{
    public record CreateAuthorDto
    {
        [Required]
        [MaxLength(50)]
        public required string FirstName { get; init; }

        [Required]
        [MaxLength(50)]
        public required string LastName { get; init; }

        [Range(-2000, 2026)]
        public int? YearOfBirth { get; init; }
    }

    public record UpdateAuthorDto
    {
        [Required]
        [MaxLength(50)]
        public required string FirstName { get; init; }

        [Required]
        [MaxLength(50)]
        public required string LastName { get; init; }

        [Range(-2000, 2026)]
        public int? YearOfBirth { get; init; }
    }

    public record ReadAuthorDto
    {
        public required int Id { get; init; }
        public required string FirstName { get; init; }
        public  string LastName { get; init; }
        public int? YearOfBirth { get; init; }
    }
}
