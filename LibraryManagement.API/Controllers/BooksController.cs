using LibraryManagement.API.DataAccess;
using LibraryManagement.API.DTOs.Books;
using LibraryManagement.API.Entities;
using LibraryManagement.API.Filters;
using LibraryManagement.API.Mapping;
using LibraryManagement.API.RequestParameters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace LibraryManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{

    private readonly LibraryDbContext _dbContext;
    private readonly BookMapper mapper;

    public BooksController(LibraryDbContext dbContext, BookMapper bookMapper)
    {
        _dbContext = dbContext;
        mapper = bookMapper;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ReadBookDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReadBookDto>> GetById(int id)
    {
        var book = await _dbContext.Books
            .Include(x => x.Category)
            .Include(x => x.Authors)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (book is null)
        {
            return Problem(
                detail: $"A book with ID {id} was not found.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        return Ok(mapper.ToReadDto(book));
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ReadBookDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReadBookDto>>> GetAll(
      [FromQuery] PaginationParameters pagination,
      [FromQuery] BookFilteringParameters filteringParameters)
    {
    
        var query = _dbContext.Books
            .Include(x => x.Category)
            .Include(x => x.Authors)
            .AsQueryable(); 

        if (filteringParameters.Title is not null)
        {
            query = query.Where(b => b.Title.Contains(filteringParameters.Title));
        }


        if (filteringParameters.AuthorId is not null)
        {
            query = query.Where(b => b.Authors.Any(a => a.Id == filteringParameters.AuthorId));
        }

        if (filteringParameters.CategoryId is not null)
        {
            query = query.Where(b => b.CategoryId == filteringParameters.CategoryId);
        }

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalCount / pagination.PageSize);

        var books = await query
            .OrderBy(b => b.Id)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        Response.Headers.Append("X-Total-Count", totalCount.ToString());    
        Response.Headers.Append("X-Total-Pages", totalPages.ToString());

        return Ok(books.Select(mapper.ToReadDto).ToList());
    }

    [HttpPost]
    [ProducesResponseType(typeof(ReadBookDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReadBookDto>> Create(CreateBookDto bookDto)
    {

        var category = await _dbContext.Categories.FindAsync(bookDto.CategoryId);

        if (category is null)
        {
            return Problem(
                detail: "Invalid category ID provided.",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        var uniqueAuthorsIds = bookDto.AuthorIds.Distinct().ToList();
        var authors = await _dbContext.Authors
                .Where(a => uniqueAuthorsIds.Contains(a.Id)).ToListAsync();

        if (authors.Count != uniqueAuthorsIds.Count)
        {
            return Problem(
                detail: "One or more author IDs provided are invalid.",
                statusCode: StatusCodes.Status400BadRequest
            );
        }


        var book = mapper.ToEntity(bookDto);
        book.AvailableCopies = book.TotalCopies;
        book.Category = category;
        book.Authors = authors;

        _dbContext.Books.Add(book);
        await _dbContext.SaveChangesAsync();

        var readDto = mapper.ToReadDto(book);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, readDto);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ReadBookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadBookDto>> Update(int id, UpdateBookDto updateBookDto)
    {
        var existingBook = await _dbContext.Books
                              .Include(b => b.Authors)
                              .FirstOrDefaultAsync(b => b.Id == id);

        if (existingBook is null)
        {
            return Problem(
                detail: $"A book with Id {id} has not been found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var category = await _dbContext.Categories.FirstOrDefaultAsync(
                category => category.Id == updateBookDto.CategoryId);

        if (category is null)
        {
            return Problem(
                detail: "Invalid category ID provided.",
                statusCode: StatusCodes.Status400BadRequest
            );
        }
        
        var uniqueAuthorsIds = updateBookDto.AuthorIds.Distinct().ToList();
        var authors = await _dbContext.Authors
                .Where(a => uniqueAuthorsIds.Contains(a.Id)).ToListAsync();

        if (authors.Count != uniqueAuthorsIds.Count)
        {
            return Problem(
                detail: "One or more author IDs provided are invalid.",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        var totalCopiesBeforeEntityUpdate = existingBook.TotalCopies;
        UpdateAvailableCopies(
            totalCopiesBeforeEntityUpdate,
            updateBookDto, 
            existingBook);

        mapper.UpdateEntity(updateBookDto, existingBook);
        existingBook.Category = category;
        existingBook.Authors = authors;

        await _dbContext.SaveChangesAsync();

        return Ok(mapper.ToReadDto(existingBook));
    }

    private static void UpdateAvailableCopies(
        int oldTotalCopies, 
        UpdateBookDto updateBookDto, 
        Book existingBook)
    {
        var newTotalCopies = updateBookDto.TotalCopies;
        var totalCopiesDelta = newTotalCopies - oldTotalCopies;

        if (totalCopiesDelta > 0)
        {
            existingBook.AvailableCopies += totalCopiesDelta;
        }
        else if (totalCopiesDelta < 0)
        {
            existingBook.AvailableCopies += totalCopiesDelta;
            //var availableCopies = existingBook.AvailableCopies;
            //var totalCopiesRemoved = -totalCopiesAdded;
            //if (availableCopies < totalCopiesRemoved)
            //{
            //    return Problem(
            //        detail: "Cannot reduce TotalCopies below the number of currently borrowed copies.",
            //        statusCode: StatusCodes.Status400BadRequest
            //    );
            //}
            //existingBook.AvailableCopies -= totalCopiesRemoved;
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id)
    {
        var bookToBeDeleted = await _dbContext.Books.FindAsync(id);

        if (bookToBeDeleted is null)
        {
            return Problem(
                detail: $"A book with Id {id} has not been found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        _dbContext.Books.Remove(bookToBeDeleted);
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }
}
