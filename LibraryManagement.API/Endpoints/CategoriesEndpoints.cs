using ErrorOr;
using FluentValidation;
using LibraryManagement.Api.Errors;
using LibraryManagement.API.Common;
using LibraryManagement.API.DataAccess;
using LibraryManagement.API.DTOs.Books;
using LibraryManagement.API.DTOs.Categories;
using LibraryManagement.API.Entities;
using LibraryManagement.API.Extensions;
using LibraryManagement.API.Filters;
using LibraryManagement.API.Mapping;
using LibraryManagement.API.RequestParameters;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace LibraryManagement.API.Endpoints;

public static class CategoriesEndpoints
{
    public static void MapCategoryEndpoints (
        this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/api/categories")
            .WithTags("Categories");

        group.MapGet("/", GetAll)
                .Produces<List<ReadCategoryDto>>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/{id:int}", GetById)
            .WithName("GetCategoryById")
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapGet("/{id:int}/books", GetBooksByCategory)
           .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", Create)
             .AddEndpointFilter<ValidationFilter<CreateCategoryDto>>()
             .ProducesProblem(StatusCodes.Status400BadRequest)
             .ProducesProblem(StatusCodes.Status409Conflict)
             .ProducesProblem(StatusCodes.Status401Unauthorized)
             .ProducesProblem(StatusCodes.Status403Forbidden)
             .RequireAuthorization(Roles.Librarian);

        group.MapPut("/{id:int}", Update)
                .AddEndpointFilter<ValidationFilter<UpdateCategoryDto>>()
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status403Forbidden)
                .RequireAuthorization(Roles.Librarian);


        group.MapDelete("/{id:int}", Delete)
                .Produces(StatusCodes.Status204NoContent)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict)
                .ProducesProblem(StatusCodes.Status401Unauthorized)
                .ProducesProblem(StatusCodes.Status403Forbidden)
                .RequireAuthorization(Roles.Librarian);

    }

    private static async Task<Results<Ok<List<ReadBookDto>>, ProblemHttpResult>> GetBooksByCategory(
        int id,
        BookMapper mapper,
        LibraryDbContext dbContext,
        HttpContext httpContext,
        int pageNumber = PaginationParameters.DefaultPageNumber,
        int pageSize = PaginationParameters.DefaultPageSize)
    {

        PaginationParameters paginationParameters = new()
        {
             PageNumber = pageNumber,
             PageSize = pageSize
        };

        var category = await dbContext.Categories
            .FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
        {
            return CategoryErrors.NotFound(id);
        }

        var query = dbContext.Books
            .Include(x => x.Category)
            .Include(x => x.Authors.OrderBy(y => y.Id))
            .Where(b => b.CategoryId == id)
            .OrderBy(x => x.Id);

        var pagedResults = await query.ToPagedResult(paginationParameters, mapper.ToReadDto);

        httpContext.Response.AppendPaginationHeaders(pagedResults);

        return TypedResults.Ok(pagedResults.Items);
    }

    private static async Task<Results<Ok<ReadCategoryDto>, ProblemHttpResult>> GetById(
            LibraryDbContext dbContext,
            CategoryMapper mapper,
            int id)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
        {
            return CategoryErrors.NotFound(id);
        }

        return TypedResults.Ok(mapper.ToReadDto(category));
    }

    private static async Task<Ok<List<ReadCategoryDto>>> GetAll(
        LibraryDbContext dbContext,
        CategoryMapper mapper)
    {
        var categories = await dbContext.Categories.OrderBy(x => x.Name).ToListAsync();
        var readDtos = categories.Select(mapper.ToReadDto).ToList();

        return TypedResults.Ok(readDtos);
    }

    public static async Task<Results<CreatedAtRoute<ReadCategoryDto>, ProblemHttpResult>> Create(
        LibraryDbContext dbContext,
        CategoryMapper mapper,
        CreateCategoryDto createDto)
    {

        if (await dbContext.Categories.AnyAsync(c => c.Name == createDto.Name))
        {
            return CategoryErrors.NameAlreadyTaken(createDto.Name);
        }

        var category = mapper.ToEntity(createDto);

        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync();

        return TypedResults.CreatedAtRoute(
           mapper.ToReadDto(category),
           "GetCategoryById",
           new { id = category.Id });
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> Delete (int id, LibraryDbContext dbContext)
    {
        var categoryToDelete = await dbContext.Categories
                    .FindAsync(id);

        if (categoryToDelete is null)
        {
            return CategoryErrors.NotFound(id);
        }

        var hasBooks = await dbContext.Books.AnyAsync(b => b.CategoryId == id);
        if (hasBooks)
        {
            return CategoryErrors.HasBooksAssigned(id);
        }

        dbContext.Categories.Remove(categoryToDelete);
        await dbContext.SaveChangesAsync();
        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<ReadCategoryDto>, ProblemHttpResult>> Update(
            int id,
            UpdateCategoryDto updatedCategory,
            LibraryDbContext dbContext,
            CategoryMapper mapper)
    {
        //if (string.IsNullOrWhiteSpace(updatedCategory.Name) || string.IsNullOrEmpty(updatedCategory.Name))
        //{
        //    return TypedResults.Problem(
        //        detail: "Category name cannot be empty",
        //        statusCode: StatusCodes.Status400BadRequest);
        //}

        var existsingCategory = await dbContext.Categories.FindAsync(id);

        if (existsingCategory is null)
        {
            return CategoryErrors.NotFound(id);

        }

        if (await dbContext.Categories.AnyAsync(c => 
            c.Id != id &&
            c.Name == updatedCategory.Name))
        {
            return CategoryErrors.NameAlreadyTaken(updatedCategory.Name);
        }

        mapper.UpdateEntity(updatedCategory, existsingCategory);
        await dbContext.SaveChangesAsync();

        return TypedResults.Ok(mapper.ToReadDto(existsingCategory));
    }
}
