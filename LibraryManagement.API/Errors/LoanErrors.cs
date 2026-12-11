using ErrorOr;
using LibraryManagement.API.DTOs.Loans;

namespace LibraryManagement.API.Errors
{
    public static class LoanErrors
    {
       public static Error LoanNotFound(int id) => Error.NotFound(
          description: $"A loan with ID {id} was not found."
      );

        public static Error LoanDataAfterDueDate()
        {
            return Error.Validation(
                description: "The loan date cannot be after the due date."
            );
        }

        public static Error BookNotFound(int bookId)
        {
            return Error.Validation(
                description: $"A book with ID {bookId} was not found."
            );
        }

        public static Error MemberNotFound(int memberId)
        {
            return Error.NotFound(
                description: $"A member with ID {memberId} was not found."
            );
        }

        public static Error NoAvailableCopies(int bookId)
        {
            return Error.Conflict(
                description: $"The book with ID {bookId} has no available copies."
            );
        }

        public static Error MemberInactive(int memberId)
        {
            return Error.Conflict(
                description: $"The member with ID {memberId} is inactive."
            );
        }

        public static Error AlreadyReturned(int id)
        {
            return Error.Conflict(
               description: $"The loan with ID {id} has already been returned."
           );
        }
    }
}
