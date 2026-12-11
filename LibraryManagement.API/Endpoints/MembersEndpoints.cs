using LibraryManagement.API.Common;
using LibraryManagement.API.DataAccess;
using LibraryManagement.API.DTOs.Loans;
using LibraryManagement.API.DTOs.Members;
using LibraryManagement.API.Filters;
using LibraryManagement.API.Mapping;
using LibraryManagement.API.RequestParameters;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;

namespace LibraryManagement.API.Endpoints;

public static class MembersEndpoints
{
    public static void MapMemberEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/api/members")
            .WithTags("Members");

        group.MapGet("/{id:int}/loans", GetLoans)
            .WithName("GetMembers")
            .Produces<ReadMemberDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapGet("/", GetAll)
            .WithName("GetMembers")
            .Produces<List<ReadMemberDto>>(StatusCodes.Status200OK);

        group.MapGet("/{id:int}", GetById)
            .WithName("GetMemberById")
            .Produces<ReadMemberDto>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", Create)
            .AddEndpointFilter<ValidationFilter<CreateMemberDto>>()
            .Produces<ReadMemberDto>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status400BadRequest);

        group.MapPut("/{id:int}", Update)
            .AddEndpointFilter<ValidationFilter<UpdateMemberDto>>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapDelete("/{id:int}", Delete)
                .WithName("DeleteMember")
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPatch("{id:int}/restore", Restore)
                .ProducesProblem(StatusCodes.Status404NotFound);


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

        var membersQuery = dbContext.Members.AsQueryable();
        var totalCount = await membersQuery.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pagination.PageSize);
        var members = await membersQuery
            .OrderBy(x => x.Id)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync();

        httpContext.Response.Headers.Append(ResponseHeaders.TotalCount, totalCount.ToString());
        httpContext.Response.Headers.Append(ResponseHeaders.TotalPages, totalPages.ToString());

        return TypedResults.Ok(members.Select(mapper.ToReadDto).ToList());
    }

    private static async Task<Results<Ok<ReadMemberDto>, ProblemHttpResult>> GetById(
        int id,
        LibraryDbContext dbContext,
        MemberMapper mapper)
    {
        var member = await dbContext.Members.FindAsync(id);

        if (member is null)
        {
            return TypedResults.Problem(
                detail: $"A member with ID {id} was not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return TypedResults.Ok(mapper.ToReadDto(member));
    }

    private static async Task<Results<Ok<List<ReadLoanDto>>, ProblemHttpResult>> GetLoans(
    int id,
    LibraryDbContext dbContext,
    LoanMapper mapper)
    {
        var member = await dbContext.Members.FindAsync(id);

        if (member is null)
        {
            return TypedResults.Problem(
                detail: $"A member with ID {id} was not found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var loans = await dbContext.Loans
            .Include(x => x.Member)
            .Where(x => x.MemberId == id)
            .OrderByDescending(x => x.LoanDate)
            .ToListAsync();

        var loanDtos = loans.Select(mapper.ToReadDto).ToList();

        return TypedResults.Ok(loanDtos);
    }


    private static async Task<Results<CreatedAtRoute<ReadMemberDto>, ProblemHttpResult>> Create(
        CreateMemberDto createDto,
        LibraryDbContext dbContext,
        MemberMapper mapper)
    {
        var member = mapper.ToEntity(createDto);
        member.IsActive = true;

        dbContext.Members.Add(member);
        await dbContext.SaveChangesAsync();

        return TypedResults.CreatedAtRoute(
            mapper.ToReadDto(member),
            "GetMemberById",
            new { id = member.Id });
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
            return TypedResults.Problem(
                detail: $"A memeber with id {id} cannot be deactivated because that have active loans",
                statusCode: StatusCodes.Status409Conflict);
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
