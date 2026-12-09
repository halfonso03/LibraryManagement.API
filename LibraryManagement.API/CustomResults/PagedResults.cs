using LibraryManagement.API.RequestParameters;

namespace LibraryManagement.API.CustomResults
{
    public record PagedResults<T>(
        List<T> Items,
        int TotalCount,
        PaginationParameters PaginationParameters) where T : class
    {
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PaginationParameters.PageSize);
    };

}
