using ErrorOr;
using LibraryManagement.API.DTOs.Loans;
using LibraryManagement.API.Entities;
using LibraryManagement.API.Extensions;
using LibraryManagement.API.RequestParameters;
using LibraryManagement.API.RequestParameters.Enums;
using LibraryManagement.API.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.API.Controllers;

[Authorize(Roles = Roles.Librarian)]
[ApiController]
[Route("api/[controller]")]
public class LoansController(ILoansService loansService) : WebApi
{

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ReadLoanDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<ReadLoanDto>> GetById(int id)
    {
        var result = await loansService.GetByIdAsync(id);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return Ok(result.Value);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ReadLoanDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReadLoanDto>>> GetAll(
        [FromQuery] PaginationParameters pagination,
        [FromQuery] LoanFilteringParameters filteringParameters,
        [FromQuery] SortingParameters<LoanSortBy> sortingParameters
    )
    {
        var result = await loansService.GetAllAsync(
            pagination,
            filteringParameters,
            sortingParameters);

        if (result.IsError)
        {
            var error = Problem(result.FirstError);
        }

        Response.AppendPaginationHeaders(result.Value);

        return Ok(result.Value.Items);

    }

    [HttpPost]
    [ProducesResponseType(typeof(ReadLoanDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ReadLoanDto>> Create(CreateLoanDto bookDto)
    {
        var result = await loansService.CreateAsync(bookDto);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
    }

    [HttpPatch("{id:int}/return")]
    [ProducesResponseType(typeof(ReadLoanDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<ReadLoanDto>> Return(int id)
    {
        ErrorOr<ReadLoanDto> result = await loansService.ReturnAsync(id);

        if (result.IsError)
        {
            return Problem(result.FirstError);
        }

        return Ok(result.Value);
    }

}

