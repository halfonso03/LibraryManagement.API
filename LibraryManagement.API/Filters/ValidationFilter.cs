using FluentValidation;
using LibraryManagement.API.DTOs.Categories;

namespace LibraryManagement.API.Filters
{
    public class ValidationFilter<T> : IEndpointFilter where T : class
    {
        public async ValueTask<object?> InvokeAsync(
            EndpointFilterInvocationContext context, 
            EndpointFilterDelegate next)
        {
            var dto = context.Arguments.OfType<T>().FirstOrDefault();
            var validator = context.HttpContext
                           .RequestServices
                           .GetRequiredService<IValidator<T>>();

            if (dto is not null && validator is not null)
            {
                var validationResult = await validator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    return Results.ValidationProblem(validationResult.ToDictionary());
                }
            }

            return await next(context);
        }
    }
}
