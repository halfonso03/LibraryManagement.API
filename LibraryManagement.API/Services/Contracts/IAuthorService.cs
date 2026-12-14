using ErrorOr;
using LibraryManagement.API.CustomResults;
using LibraryManagement.API.DTOs.Authors;
using LibraryManagement.API.RequestParameters;
using Microsoft.AspNetCore.JsonPatch;

namespace LibraryManagement.API.Services.Contracts;

public interface IAuthorService
{
    Task<ErrorOr<ReadAuthorDetailDto>> GetByIdAsync(int id);
    Task<ErrorOr<PagedResult<ReadAuthorDto>>> GetAllAsync(PaginationParameters pagination);
    Task<ErrorOr<ReadAuthorDetailDto>> CreateAsync(CreateAuthorDto authorDto);
    Task<ErrorOr<ReadAuthorDetailDto>> UpdateAsync(int id, UpdateAuthorDto authorDto);
    Task<ErrorOr<Deleted>> DeleteAsync(int id);

    Task<ErrorOr<ReadAuthorDetailDto>> PatchAsync(int id, JsonPatchDocument<PatchAuthorDto> patchDocument);
}
