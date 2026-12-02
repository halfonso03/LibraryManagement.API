using LibraryManagement.API.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using System.Reflection.Metadata.Ecma335;

namespace LibraryManagement.API.Endpoints;

public static class CategoriesEndpoints
{
    private static List<Category> _categories =
        [
         new () { Id = 1, Name = "Biography"},
         new () { Id = 2, Name = "Novel"},
        ];

    public static void MapCategoryEndpoints (
        this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/api/categories")
            .WithTags("Categories");

        group.MapGet("/", GetAll)
                .WithName("GetCategoryById")
                .Produces<Category>(StatusCodes.Status200OK)
                .Produces(StatusCodes.Status404NotFound);

        group.MapGet("/{id:int}", GetById)
            .ProducesProblem(StatusCodes.Status404NotFound);
        
        group.MapPost("/", Create)
             .ProducesProblem(StatusCodes.Status400BadRequest)
             .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPut("/{id:int}", Update)
                .ProducesProblem(StatusCodes.Status400BadRequest)
                .ProducesProblem(StatusCodes.Status404NotFound)
                .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{id:int}", Delete)
                .Produces(StatusCodes.Status204NoContent)
                .ProducesProblem(StatusCodes.Status404NotFound);

    }


    private static async Task<Results<Ok<Category>, ProblemHttpResult>> GetById(int id)
    {
        var category = _categories.FirstOrDefault(c => c.Id == id);

        if (category is null)
        {
            return TypedResults.Problem(detail: $"A category with id {id} cannot be empty.",
               statusCode: StatusCodes.Status404NotFound);
        }

        return TypedResults.Ok(category);
    }

    private static async Task<Ok<List<Category>>> GetAll()
    {
        var categories = await Task.FromResult(_categories);

        return TypedResults.Ok(categories);
    }

    public static async Task<Results<CreatedAtRoute<Category>, ProblemHttpResult>> Create(Category category)
    {
        if (string.IsNullOrEmpty(category.Name))
        {
            return TypedResults.Problem(
               detail: $"The category name cannot be empty",
               statusCode: StatusCodes.Status400BadRequest);
        }

        if (_categories.Any(c => c.Name == category.Name))
        {
            return TypedResults.Problem(
                detail: $"A category with the name: {category.Name} already exists.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        if(_categories.Any(c => c.Id == category.Id))
        {
            return TypedResults.Problem(
                detail: $"A category with the id: {category.Id} already exists.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        _categories.Add(category);

        return TypedResults.CreatedAtRoute(
            category,
            "GetCategoryById",
            new { id = category.Id });
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> Delete (int id)
    {
        if (!_categories.Any(c => c.Id == id))
        {
            return TypedResults.Problem(
                detail: $"The category with id {id} could not be found.",
                statusCode: StatusCodes.Status404NotFound);
        }

        _categories.Remove(_categories.Single(c => c.Id == id));

        return TypedResults.NoContent();
    }

    private static async Task<Results<Ok<Category>, ProblemHttpResult>> Update(
            int id,
            Category updatedCategory)
    {

        if (string.IsNullOrWhiteSpace(updatedCategory.Name))
        {
            return TypedResults.Problem(
                detail: "Category name cannot be empty",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var existsingCategory = _categories.FirstOrDefault(
            c => c.Id == id);

        if (existsingCategory is null)
        {
            return TypedResults.Problem(
                detail: $"A category with Id {id} has not been found",
                statusCode: StatusCodes.Status400BadRequest);
        }

        if (_categories.Any(c => 
            c.Id != id &&
            c.Name == updatedCategory.Name))
        {
            return TypedResults.Problem(
              detail: $"A category with the name {updatedCategory.Name} already exists",
              statusCode: StatusCodes.Status400BadRequest);
        }
        existsingCategory.Name = updatedCategory.Name;

        return TypedResults.Ok(existsingCategory);
    }
}
