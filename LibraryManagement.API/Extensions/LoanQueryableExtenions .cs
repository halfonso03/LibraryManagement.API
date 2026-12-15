using LibraryManagement.API.Entities;
using LibraryManagement.API.RequestParameters;
using LibraryManagement.API.RequestParameters.Enums;
using System.Runtime.CompilerServices;

namespace LibraryManagement.API.Extensions
{
    public static class LoanQueryableExtenions
    {
        public static IQueryable<Loan> ApplyFiltering(
            this IQueryable<Loan> query,
            LoanFilteringParameters loanFilteringParameters)
        {
            if (loanFilteringParameters.BookId is not null)
            {
                query = query.Where(b => b.BookId == loanFilteringParameters.BookId);
            }

            if (loanFilteringParameters.MemberId is not null)
            {
                query = query.Where(b => b.MemberId == loanFilteringParameters.MemberId);
            }

            if (loanFilteringParameters.LoanStatus is not null)
            {
                query = loanFilteringParameters.LoanStatus switch
                {
                    LoanStatus.Active => query.Where(b => b.ReturnDate == null),
                    LoanStatus.Overdue => query.Where(b => b.ReturnDate == null && b.DueDate < DateOnly.FromDateTime(DateTime.UtcNow)),
                    LoanStatus.Returned => query.Where(b => b.ReturnDate != null),
                    _ => throw new ArgumentOutOfRangeException(
                            nameof(loanFilteringParameters.LoanStatus),
                            loanFilteringParameters.LoanStatus.ToString(),
                            "Unsupported Loan Status")
                };
            }

            return query;
        }
        public static IOrderedQueryable<Loan> ApplySorting(
        this IQueryable<Loan> query,
        SortingParameters<LoanSortBy> sortingParameters)
        {
            IOrderedQueryable<Loan> orderedQuery = sortingParameters.SortBy switch
            {
                LoanSortBy.DueDate => sortingParameters.SortDirection == SortDirection.Asc
                    ? query.OrderBy(b => b.DueDate)
                    : query.OrderByDescending(b => b.DueDate),
                LoanSortBy.LoanDate => sortingParameters.SortDirection == SortDirection.Asc
                    ? query.OrderBy(b => b.LoanDate)
                    : query.OrderByDescending(b => b.LoanDate),
                _ => query.OrderBy(b => b.Id)
            };

            return orderedQuery.ThenBy(x => x.Id);
        }
    }
}
