using ErrorOr;
using LibraryManagement.API.DTOs.Authors;
using LibraryManagement.API.RequestParameters;

namespace LibraryManagement.API.Services.Contracts;

public interface IAuthorService
{
    Task<ErrorOr<ReadAuthorDetailDto>> GetByIdAsync(int id);
    Task<ErrorOr<List<ReadAuthorDto>>> GetAllAsync(PaginationParameters pagination);
    Task<ErrorOr<ReadAuthorDetailDto>> CreateAsync(CreateAuthorDto authorDto);
    Task<ErrorOr<ReadAuthorDetailDto>> UpdateAsync(int id, UpdateAuthorDto authorDto);
    Task<ErrorOr<Deleted>> DeleteAsync(int id);
}
