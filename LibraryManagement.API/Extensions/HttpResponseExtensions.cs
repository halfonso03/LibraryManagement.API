using LibraryManagement.API.Common;
using LibraryManagement.API.CustomResults;

namespace LibraryManagement.API.Extensions
{
    public static class HttpResponseExtensions
    {
        public static void AppendPaginationHeaders<T>(
            this HttpResponse response,
            PagedResult<T> pagedResult) 
        {
            AppendPaginationHeaders(response, pagedResult.TotalPages, pagedResult.TotalCount);
        }

        public static void AppendPaginationHeaders(
        this HttpResponse response,
        int totalCount, int totalPages)
        {
            response.Headers.Append(ResponseHeaders.TotalCount, totalCount.ToString());
            response.Headers.Append(ResponseHeaders.TotalPages, totalPages.ToString());
        }
    }
}
