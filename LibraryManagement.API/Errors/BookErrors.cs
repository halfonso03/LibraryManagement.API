using ErrorOr;

namespace LibraryManagement.API.Errors
{
    public static class BookErrors
    {
        public static Error CategoryNotFound(int id) => Error.Validation(
            description: $"The provided category ID {id} does not exist."
        );

        public static Error AuthorsNotFound() => Error.Validation(
            description: "One or more author IDs provided are invalid."
        );
    }
}
