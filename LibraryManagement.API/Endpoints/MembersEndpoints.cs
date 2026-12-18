using LibraryManagement.API.Common;
using LibraryManagement.API.DataAccess;
using LibraryManagement.API.DTOs.Loans;
using LibraryManagement.API.DTOs.Members;
using LibraryManagement.API.Entities;
using LibraryManagement.API.Errors;
using LibraryManagement.API.Extensions;
using LibraryManagement.API.Filters;
using LibraryManagement.API.Mapping;
using LibraryManagement.API.RequestParameters;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Security.Claims;

namespace LibraryManagement.API.Endpoints;

public static class MembersEndpoints
{
    public static void MapMemberEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/api/members")
            .WithTags("Members");

        group.MapGet("/{id:int}/loans", GetLoans)
            .WithName("GetLoans")
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .RequireAuthorization();

        group.MapGet("/", GetAll)
            .WithName("GetMembers")
            .Produces<List<ReadMemberDto>>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .RequireAuthorization(Roles.Librarian);

        group.MapGet("/{id:int}", GetById)
            .WithName("GetMemberById")
            .Produces<ReadMemberDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .RequireAuthorization(Roles.Librarian);

        group.MapPut("/{id:int}", Update)
            .AddEndpointFilter<ValidationFilter<UpdateMemberDto>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden)
            .RequireAuthorization(Roles.Librarian);

        group.MapDelete("/{id:int}", Delete)
                .WithName("DeleteMember")
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status403Forbidden)
                .RequireAuthorization(Roles.Librarian);

        group.MapPatch("{id:int}/restore", Restore)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status403Forbidden)
                .RequireAuthorization(Roles.Librarian);


    }

    private static async Task<Ok<List<ReadMemberDto>>> GetAll(
        MemberMapper mapper,
        LibraryDbContext dbContext,
        HttpContext httpContext,
        int pageNumber = PaginationParameters.DefaultPageNumber,
        int pageSize = PaginationParameters.DefaultPageSize)
    {
        var pagination = new PaginationParameters
        {
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        var query = dbContext.Members.OrderBy(x => x.Id);

        var pagedResults = await query.ToPagedResult(pagination, mapper.ToReadDto);

        httpContext.Response.AppendPaginationHeaders(pagedResults);

        return TypedResults.Ok(pagedResults.Items);
    }

    private static async Task<Results<Ok<ReadMemberDto>, ProblemHttpResult>> GetById(
        int id,
        LibraryDbContext dbContext,
        MemberMapper mapper)
    {
        var member = await dbContext.Members.FindAsync(id);

        if (member is null)
        {
            return MemberErrors.NotFound(id);
        }

        return TypedResults.Ok(mapper.ToReadDto(member));
    }

    private static async Task<Results<Ok<List<ReadLoanDto>>, ProblemHttpResult>> GetLoans(
                int id,
                LibraryDbContext dbContext,
                LoanMapper mapper,
                ClaimsPrincipal claimsPrincipal)
    {

        var currentUserId = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        var isLibrarian = claimsPrincipal.IsInRole(Roles.Librarian);

        var member = await dbContext.Members.FindAsync(id);

        if (member is null)
        {
            return TypedResults.Problem(
                detail: $"A member with ID {id} was not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        if (!isLibrarian && member.UserId != currentUserId)
        {
            return MemberErrors.Forbidden();
        }

        var loans = await dbContext.Loans
            .Include(x => x.Member)
            .Include(x => x.Book)
            .Where(x => x.MemberId == id)
            .OrderByDescending(x => x.LoanDate)
            .ThenByDescending(x => x.Id)
            .ToListAsync();

        var loanDtos = loans.Select(mapper.ToReadDto).ToList();

        return TypedResults.Ok(loanDtos);
    }

    private static async Task<Results<Ok<ReadMemberDto>, ProblemHttpResult>> Update(
        int id,
        UpdateMemberDto updateDto,
        LibraryDbContext dbContext,
        MemberMapper mapper)
    {
        var member = await dbContext.Members.FindAsync(id);

        if (member is null)
        {
            return TypedResults.Problem(
                detail: $"A member with Id {id} has not been found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        mapper.UpdateEntity(updateDto, member);
        await dbContext.SaveChangesAsync();

        return TypedResults.Ok(mapper.ToReadDto(member));
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> Delete(
        int id,
        LibraryDbContext dbContext)
    {
        var hasActiveLoans = await dbContext.Loans.AnyAsync(
            x => x.MemberId == id && x.ReturnDate == null);

        if (hasActiveLoans)
        {
            return MemberErrors.HasActiveLoans(id);
        }

        return await SetMemberActiveStatus(id, false, dbContext);
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> Restore(
        int id,
        LibraryDbContext dbContext)
    {
        return await SetMemberActiveStatus(id, true, dbContext);
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> SetMemberActiveStatus(
     int id,
     bool isActive,
     LibraryDbContext dbContext)
    {
        var member = await dbContext.Members.FindAsync(id);
        if (member is null)
        {
            return TypedResults.Problem(
                detail: $"A member with Id {id} has not been found.",
                statusCode: StatusCodes.Status404NotFound);
        }
        member.IsActive = isActive;
        await dbContext.SaveChangesAsync();
        return TypedResults.NoContent();
    }
}
