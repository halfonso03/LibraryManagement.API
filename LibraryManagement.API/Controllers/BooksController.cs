using LibraryManagement.API.Common;
using LibraryManagement.API.DataAccess;
using LibraryManagement.API.DTOs.Books;
using LibraryManagement.API.Filters;
using LibraryManagement.API.RequestParameters;
using LibraryManagement.API.RequestParameters.Enums;
using LibraryManagement.API.Services.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace LibraryManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(IBookService bookService) : WebApi
{

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ReadBookDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReadBookDto>> GetById(int id)
    {
        var result = await bookService.GetByIdAsync(id);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return Ok(result.Value);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ReadBookDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReadBookDto>>> GetAll(
        [FromQuery] PaginationParameters pagination,
        [FromQuery] BookFilteringParameters filteringParameters,
        [FromQuery] SortingParameters<BookSortBy> sortingParameters
    )
    {
        var result = await bookService.GetAllAsync(
            pagination, 
            filteringParameters, 
            sortingParameters); 

        if (result.IsError)
        {
            var error = Problem(result.FirstError);
        }

        Response.Headers.Append(ResponseHeaders.TotalCount, result.Value.TotalCount.ToString());
        Response.Headers.Append(ResponseHeaders.TotalPages, result.Value.TotalPages.ToString());

        return Ok(result.Value.Items);
    
    }

    [HttpPost]
    [ProducesResponseType(typeof(ReadBookDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ReadBookDto>> Create(CreateBookDto bookDto)
    {
        var result = await bookService.CreateAsync(bookDto);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ReadBookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadBookDto>> Update(int id, UpdateBookDto updateBookDto)
    {
        var result = await bookService.UpdateAsync(id, updateBookDto);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return Ok(result.Value);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]

    public async Task<ActionResult> Delete(int id)
    {
        var result = await bookService.DeleteAsync(id);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return NoContent();
    }
}
