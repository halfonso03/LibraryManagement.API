using FluentValidation;
using LibraryManagement.API.Common;
using LibraryManagement.API.DataAccess;
using LibraryManagement.API.DTOs.Books;
using LibraryManagement.API.DTOs.Categories;
using LibraryManagement.API.Extensions;
using LibraryManagement.API.Filters;
using LibraryManagement.API.Mapping;
using LibraryManagement.API.RequestParameters;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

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

        group.MapGet("/{id:int}/books", GetBooksByCategoryId)
           .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", Create)
             .AddEndpointFilter<ValidationFilter<CreateCategoryDto>>()
             .ProducesProblem(StatusCodes.Status400BadRequest)
             .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPut("/{id:int}", Update)
                .AddEndpointFilter<ValidationFilter<UpdateCategoryDto>>()
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{id:int}", Delete)
                .Produces(StatusCodes.Status204NoContent)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static async Task<Results<Ok<List<ReadBookDto>>, ProblemHttpResult>> GetBooksByCategoryId(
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
            return TypedResults.Problem(
                detail: $"A category with id {id} cannot be empty.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var books = dbContext.Books
            .Where(b => b.CategoryId == id)
            .OrderBy(x =>x.Title)
            .Skip((paginationParameters.PageNumber - 1) * paginationParameters.PageSize)
            .Take(paginationParameters.PageSize)
            .Select(mapper.ToReadDto)
            .ToList();

        var totalCount = dbContext.Books.Count(b => b.CategoryId == id);
        var totalPages = (int)Math.Ceiling(totalCount / (double)paginationParameters.PageSize);
        
        httpContext.Response.Headers.Append(ResponseHeaders.TotalCount, totalCount.ToString());
        httpContext.Response.Headers.Append(ResponseHeaders.TotalPages, totalPages.ToString());

        return TypedResults.Ok(books);
    }

    private static async Task<Results<Ok<ReadCategoryDto>, ProblemHttpResult>> GetById(
            LibraryDbContext dbContext,
            CategoryMapper mapper,
            int id)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);

        if (category is null)
        {
            return TypedResults.Problem(
                detail: $"A category with id {id} cannot be empty.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return TypedResults.Ok(mapper.ToReadDto(category));
    }

    private static async Task<Ok<List<ReadCategoryDto>>> GetAll(
        LibraryDbContext dbContext,
        CategoryMapper mapper)
    {
        var categories = await dbContext.Categories.ToListAsync();
        var readDtos = categories.Select(mapper.ToReadDto).OrderBy(x => x.Name).ToList();

        return TypedResults.Ok(readDtos);
    }

    public static async Task<Results<CreatedAtRoute<ReadCategoryDto>, ProblemHttpResult>> Create(
        LibraryDbContext dbContext,
        CategoryMapper mapper,
        CreateCategoryDto createDto)
    {

        if (await dbContext.Categories.AnyAsync(c => c.Name == createDto.Name))
        {
            return TypedResults.Problem(
                detail: $"A category with the name: {createDto.Name} already exists.",
                statusCode: StatusCodes.Status409Conflict);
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
            return TypedResults.Problem(
                detail: $"The category with id {id} could not be found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var hasBooks = await dbContext.Books.AnyAsync(b => b.CategoryId == id);
        if (hasBooks)
        {
            return TypedResults.Problem(
                detail: $"Cannot delete category with id {id} because it has associated books.",
                statusCode: StatusCodes.Status409Conflict);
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
            return TypedResults.Problem(
                detail: $"A category with Id {id} has not been found",
                statusCode: StatusCodes.Status404NotFound);
        }

        if (await dbContext.Categories.AnyAsync(c => 
            c.Id != id &&
            c.Name == updatedCategory.Name))
        {
            return TypedResults.Problem(
              detail: $"A category with the name {updatedCategory.Name} already exists",
              statusCode: StatusCodes.Status409Conflict);
        }
        mapper.UpdateEntity(updatedCategory, existsingCategory);
        await dbContext.SaveChangesAsync();

        return TypedResults.Ok(mapper.ToReadDto(existsingCategory));
    }
}
