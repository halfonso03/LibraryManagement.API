using ErrorOr;
using LibraryManagement.API.CustomResults;
using LibraryManagement.API.DTOs.Books;
using LibraryManagement.API.RequestParameters;
using LibraryManagement.API.RequestParameters.Enums;

namespace LibraryManagement.API.Services.Contracts
{
    public interface IBookService
    {
        Task<ErrorOr<ReadBookDto>> GetByIdAsync(int id);
        Task<ErrorOr<ReadBookDto>> UpdateAsync(int id, UpdateBookDto updateDto);
        Task<ErrorOr<ReadBookDto>> CreateAsync(CreateBookDto createDto);
        Task<ErrorOr<PagedResults<ReadBookDto>>> GetAllAsync(PaginationParameters pagination, BookFilteringParameters filteringParameters, SortingParameters<BookSortBy> sortingParameters);
        Task<ErrorOr<Deleted>> DeleteAsync(int id);
    }
}
