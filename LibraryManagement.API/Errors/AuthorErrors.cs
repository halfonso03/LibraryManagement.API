using ErrorOr;

namespace LibraryManagement.API.Errors;

public static class AuthorErrors
{
    public static Error AuthorNotFound(int id) => Error.NotFound(
        description: $"An author with ID {id} was not found."
    );

    public static Error AuthorNotFoundForUpdate(int id) => Error.NotFound(
        description: $"An author with Id {id} has not been found."
    );

    public static Error AuthorNotFoundForDelete(int id) => Error.NotFound(
        description: $"An author with Id {id} has not been found."
    );

    public static Error InvalidName() => Error.Validation(
        description: "Author's first name and last name cannot be empty."
    );

    public static Error HasAssociatedBooks(int id) => Error.Conflict(
        description: $"Cannot delete author with Id {id} because they have associated books."
    );
}
