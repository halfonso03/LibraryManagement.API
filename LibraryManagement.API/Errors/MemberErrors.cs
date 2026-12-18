using ErrorOr;
using LibraryManagement.API.DTOs.Loans;
using Microsoft.AspNetCore.Http.HttpResults;

namespace LibraryManagement.API.Errors
{
    public static class MemberErrors
    {
        public static ProblemHttpResult NotFound(int id) => TypedResults.Problem(
                detail: $"A member with ID {id} was not found.",
                statusCode: StatusCodes.Status404NotFound);

        public static ProblemHttpResult HasActiveLoans(int id) => TypedResults.Problem(
                detail: $"A memeber with id {id} cannot be deactivated because that have active loans",
                statusCode: StatusCodes.Status409Conflict);

        public static ProblemHttpResult Forbidden() => TypedResults.Problem(
            detail: $"The current user is not allowed to access this resoruce.",
            statusCode: StatusCodes.Status409Conflict);
    }
}
