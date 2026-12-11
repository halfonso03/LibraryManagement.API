using Microsoft.VisualBasic;

namespace LibraryManagement.API.Entities;

public class Loans
{
    public int Id { get; set; }

    public required int BookId { get; set; }

    public required int MemberId { get; set; }   

    public Book? Book { get; set; }
    public Member? Member { get; set; }

    public DateOnly LoanDate { get; set; }

    public DateOnly DueDate { get; set; }
    public DateOnly ReturnDate { get; set; }

    public LoanStatus Status =>
        ReturnDate == default 
        ? LoanStatus.Returned 
        : DueDate < DateOnly.FromDateTime(DateTime.Now) 
        ? LoanStatus.Overdue 
        : LoanStatus.Active;

}


public enum  LoanStatus
{
    Returned,
    Overdue,
    Active
}