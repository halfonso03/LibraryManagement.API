using ErrorOr;
using LibraryManagement.API.CustomResults;
using LibraryManagement.API.DataAccess;
using LibraryManagement.API.DTOs.Authors;
using LibraryManagement.API.Errors;
using LibraryManagement.API.Mapping;
using LibraryManagement.API.RequestParameters;
using LibraryManagement.API.Services.Contracts;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Services;

public class AuthorsService(
    LibraryDbContext dbContext,
    AuthorMapper mapper) : IAuthorService
{
    public async Task<ErrorOr<ReadAuthorDetailDto>> GetByIdAsync(int id)
    {
        var author = await dbContext.Authors
            .Include(author => author.Books)
            .FirstOrDefaultAsync(author => author.Id == id);

        if (author is null)
        {
            return AuthorErrors.AuthorNotFound(id);
        }

        return mapper.ToReadDetailDto(author);
    }

    public async Task<ErrorOr<PagedResult<ReadAuthorDto>>> GetAllAsync(
      PaginationParameters pagination)
    {
        var query = dbContext.Authors
            .OrderBy(author => author.Id)
            .AsQueryable();

        var totalCount = await query.CountAsync();

        var authors = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        var readDtos = authors
            .Select(mapper.ToReadDto)
            .ToList();

        return new PagedResult<ReadAuthorDto>(
            readDtos,
            totalCount,
            pagination);
    }

    public async Task<ErrorOr<ReadAuthorDetailDto>> CreateAsync(CreateAuthorDto authorDto)
    {
        if (string.IsNullOrWhiteSpace(authorDto.FirstName) ||
            string.IsNullOrWhiteSpace(authorDto.LastName))
        {
            return AuthorErrors.InvalidName();
        }

        var author = mapper.ToEntity(authorDto);
        dbContext.Authors.Add(author);
        await dbContext.SaveChangesAsync();

        return mapper.ToReadDetailDto(author);
    }

    public async Task<ErrorOr<ReadAuthorDetailDto>> UpdateAsync(int id, UpdateAuthorDto authorDto)
    {
        var existingAuthor = await dbContext.Authors
            .Include(author => author.Books)
            .FirstOrDefaultAsync(author => author.Id == id);

        if (existingAuthor is null)
        {
            return AuthorErrors.AuthorNotFoundForUpdate(id);
        }

        mapper.UpdateEntity(authorDto, existingAuthor);
        await dbContext.SaveChangesAsync();

        return mapper.ToReadDetailDto(existingAuthor);
    }

    public async Task<ErrorOr<Deleted>> DeleteAsync(int id)
    {
        var author = await dbContext.Authors
            .Include(author => author.Books)
            .FirstOrDefaultAsync(author => author.Id == id);

        if (author is null)
        {
            return AuthorErrors.AuthorNotFoundForDelete(id);
        }

        if (author.Books.Count != 0)
        {
            return AuthorErrors.HasAssociatedBooks(id);
        }

        dbContext.Authors.Remove(author);
        await dbContext.SaveChangesAsync();

        return Result.Deleted;
    }

    public async Task<ErrorOr<ReadAuthorDetailDto>> PatchAsync(int id, JsonPatchDocument<PatchAuthorDto> patchDocument)
    {
        var existingAuthor = await dbContext.Authors
           .Include(author => author.Books)
           .FirstOrDefaultAsync(author => author.Id == id);

        if (existingAuthor is null)
        {
            return AuthorErrors.AuthorNotFoundForUpdate(id);
        }

        var patchDto = mapper.ToPatchDto(existingAuthor);

 

        mapper.UpdateEntity(patchDto, existingAuthor);
        await dbContext.SaveChangesAsync();

        return mapper.ToReadDetailDto(existingAuthor);
    }
}
