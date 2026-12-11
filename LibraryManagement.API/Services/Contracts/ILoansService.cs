using ErrorOr;
using LibraryManagement.API.CustomResults;
using LibraryManagement.API.DTOs.Books;
using LibraryManagement.API.DTOs.Loans;
using LibraryManagement.API.RequestParameters;
using LibraryManagement.API.RequestParameters.Enums;

namespace LibraryManagement.API.Services.Contracts
{
    public interface ILoansService
    {
        Task<ErrorOr<ReadLoanDto>> GetByIdAsync(int id);
        Task<ErrorOr<PagedResult<ReadLoanDto>>> GetAllAsync(
           PaginationParameters pagination,
           LoanFilteringParameters filteringParameters,
           SortingParameters<LoanSortBy> sortingParameters);
        Task<ErrorOr<ReadLoanDto>> CreateAsync(CreateLoanDto loanDto);
        Task<ErrorOr<ReadLoanDto>> ReturnAsync(int id);
    }
}
