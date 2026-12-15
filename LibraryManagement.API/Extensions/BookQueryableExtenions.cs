using LibraryManagement.API.Entities;
using LibraryManagement.API.RequestParameters;
using LibraryManagement.API.RequestParameters.Enums;
using System.Runtime.CompilerServices;

namespace LibraryManagement.API.Extensions
{
    public static class BookQueryableExtenions
    {
        public static IQueryable<Book> ApplyFiltering(
            this IQueryable<Book> query,
            BookFilteringParameters bookFilteringParameters)
        {
            if (bookFilteringParameters.Title is not null)
            {
                query = query.Where(b => b.Title.Contains(bookFilteringParameters.Title));
            }

            if (bookFilteringParameters.AuthorId is not null)
            {
                query = query.Where(b => b.Authors.Any(a => a.Id == bookFilteringParameters.AuthorId));
            }

            if (bookFilteringParameters.CategoryId is not null)
            {
                query = query.Where(b => b.CategoryId == bookFilteringParameters.CategoryId);
            }

            return query;
        }

        public static IOrderedQueryable<Book> ApplySorting(
          this IQueryable<Book> query,
          SortingParameters<BookSortBy>  sortingParameters)
        {
            IOrderedQueryable<Book> orderedQuery = sortingParameters.SortBy switch
            {
                BookSortBy.Title => sortingParameters.SortDirection == SortDirection.Asc
                    ? query.OrderBy(b => b.Title)
                    : query.OrderByDescending(b => b.Title),
                BookSortBy.AvailableCopies => sortingParameters.SortDirection == SortDirection.Asc
                    ? query.OrderBy(b => b.AvailableCopies)
                    : query.OrderByDescending(b => b.AvailableCopies),
                _ => query.OrderBy(b => b.Id)
            };
     
            return orderedQuery.ThenBy(x => x.Id);
        }
    }
}
