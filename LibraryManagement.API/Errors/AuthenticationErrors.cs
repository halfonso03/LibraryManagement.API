using ErrorOr;
using LibraryManagement.API.DTOs.Members;

namespace LibraryManagement.API.Errors
{
    public class AuthenticationErrors
    {
        internal static Error InvalidCredentials()
        {
            return Error.Unauthorized(description: "The email or password is incorrect");
        }

        internal static Error RegistrationFailed(string description)
        {
            return Error.Validation(description: description);
        }
    }
}
