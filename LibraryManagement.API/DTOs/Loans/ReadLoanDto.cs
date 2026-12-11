using LibraryManagement.API.Entities;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.API.DTOs.Loans
{
    public record ReadLoanDto
    {
        public required int Id { get; init; }
        public required int BookId { get; init; }
        public required string BookTitle { get; init; }

        public int MemberId { get; init; }
        public required string MemberFirstName { get; init; }
        public required string MemberLastName { get; init; }

        public required DateOnly LoanDate { get; init; }
        public required DateOnly DueDate { get; init; }
        public DateOnly? ReturnDate { get; init; }
        public required LoanStatus Status { get; init; }
    }

    public class CreateLoanDto
    {
        [Required]
        public required int BookId { get; init; }
        [Required]
        public required int MemberId { get; init; }
        [Required]
        public required DateOnly LoanDate { get; init; }
        [Required]
        public required DateOnly DueDate { get; init; }
    }
}
