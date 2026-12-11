using ErrorOr;
using LibraryManagement.API.DTOs.Loans;

namespace LibraryManagement.API.Errors
{

    public static class BookErrors
    {
        public static Error BookNotFound(int id) => Error.NotFound(
            description: $"A book with ID {id} was not found."
        );

        public static Error CategoryNotFound(int id) => Error.Validation(
            description: $"The provided category ID {id} does not exist."
        );

        public static Error AuthorsNotFound() => Error.Validation(
            description: "One or more author IDs provided are invalid."
        );

        public static Error BookNotFoundForUpdate(int id) => Error.NotFound(
            description: $"A book with Id {id} has not been found."
        );

        public static Error InvalidCategory() => Error.Validation(
            description: "Invalid category ID provided."
        );

        public static Error HasLoans(int id) =>
            Error.NotFound(
            description: $"A book with Id {id} is on loan and cannot be deleted."
        );

        public static Error NotEnoughAvailableCopies(int id) => Error.Validation(
            description: $"A book with Id {id} cannot have totalCopies reduced below the number of active loans."
        );
    }
}
