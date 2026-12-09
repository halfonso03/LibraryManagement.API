using LibraryManagement.API.DataAccess;
using LibraryManagement.API.DTOs.Authors;
using LibraryManagement.API.Entities;
using LibraryManagement.API.Filters;
using LibraryManagement.API.Mapping;
using LibraryManagement.API.RequestParameters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.API.Controllers;

[ServiceFilter(typeof(LogActionFilter))]
[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
    private readonly LibraryDbContext _dbContext;
    private readonly AuthorMapper mapper;

    public AuthorsController(LibraryDbContext dbContext, AuthorMapper authorMapper)
    {
        _dbContext = dbContext;
        mapper = authorMapper;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ReadAuthorDetailDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReadAuthorDetailDto>> GetById(int id)
    {
        var author = await _dbContext.Authors
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.Id == id);

        if (author is null)
        {
            return Problem(
                detail: $"An author with ID {id} was not found.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        return Ok(mapper.ToReadDetailDto(author));
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ReadAuthorDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReadAuthorDto>>> GetAll(
        [FromQuery] PaginationParameters pagination)
    {
        var authors = await _dbContext.Authors
                .OrderBy(b => b.Id)
                .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                .Take(pagination.PageSize)
                .ToListAsync();

        return Ok(authors.Select(mapper.ToReadDto).ToList());
    }

    [HttpPost]
    [ProducesResponseType(typeof(ReadAuthorDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReadAuthorDetailDto>> Create(CreateAuthorDto authorDto)
    {
        if (string.IsNullOrWhiteSpace(authorDto.FirstName) ||
            string.IsNullOrWhiteSpace(authorDto.LastName))
        {
            return Problem(
                detail: "Author's first name and last name cannot be empty.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var author = mapper.ToEntity(authorDto);

        _dbContext.Authors.Add(author);
        await _dbContext.SaveChangesAsync();

        var readDto = mapper.ToReadDetailDto(author);
        return CreatedAtAction(nameof(GetById), new { id = author.Id }, readDto);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ReadAuthorDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadAuthorDetailDto>> Update(int id, UpdateAuthorDto authorDto)
    {
        var existingAuthor = await _dbContext.Authors
                        .Include(x => x.Books)
                        .FirstOrDefaultAsync(x => x.Id == id);

        if (existingAuthor is null)
        {
            return Problem(
                detail: $"An author with Id {id} has not been found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        mapper.UpdateEntity(authorDto, existingAuthor);

        await _dbContext.SaveChangesAsync();

        return Ok(mapper.ToReadDetailDto(existingAuthor));
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id)
    {
        var authorToBeDeleted = await _dbContext.Authors
                        .Include(x => x.Books)
                        .FirstOrDefaultAsync(x => x.Id == id);


        if (authorToBeDeleted is null)
        {
            return Problem(
                detail: $"An author with Id {id} has not been found.",
                statusCode: StatusCodes.Status404NotFound);
        }
        if (authorToBeDeleted.Books.Any())
        {
            return Problem(
                detail: $"Cannot delete author with Id {id} because they have associated books.",
                statusCode: StatusCodes.Status409Conflict);
        }

        _dbContext.Authors.Remove(authorToBeDeleted);
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }
}
