using FluentValidation;
using LibraryManagement.API.DTOs.Categories;

namespace LibraryManagement.API.Validators.Categories
{
    public class CreateCategoryDtoValidator : AbstractValidator<CreateCategoryDto>
    {
        public CreateCategoryDtoValidator()
        {
             RuleFor(c => c.Name)
                    .NotEmpty().WithMessage("Category name cannot be empty.")
                    .MaximumLength(50).WithMessage("Category name cannot exceed 50 characters.");
        }
    }
}
