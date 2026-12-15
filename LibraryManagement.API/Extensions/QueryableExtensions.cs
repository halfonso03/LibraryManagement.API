using LibraryManagement.API.CustomResults;
using LibraryManagement.API.RequestParameters;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Extensions
{
    public static class QueryableExtensions
    {
        public static async Task<PagedResult<TReadDto>> ToPagedResult<TEntity, TReadDto>(
            this IOrderedQueryable<TEntity> query,
            PaginationParameters paginationParameters,
            Func<TEntity, TReadDto> converter)
        {
            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((paginationParameters.PageNumber - 1) * paginationParameters.PageSize)
                .Take(paginationParameters.PageSize)
                .ToListAsync();

            var readDtos = items
                .Select(converter)
                .ToList();

            return new PagedResult<TReadDto>(
                readDtos,
                totalCount,
                paginationParameters);

        }
    }
}
