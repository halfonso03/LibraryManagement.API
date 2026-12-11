using FluentValidation;
using LibraryManagement.API.DTOs.Members;

namespace LibraryManagement.API.Validators.Members;

public class CreateMemberDtoValidator : AbstractValidator<CreateMemberDto>
{
    public CreateMemberDtoValidator()
    {
        RuleFor(member => member.FirstName)
            .NotEmpty().WithMessage("Member first name cannot be empty.")
            .MaximumLength(50).WithMessage("Member first name cannot exceed 50 characters.");

        RuleFor(member => member.LastName)
            .NotEmpty().WithMessage("Member last name cannot be empty.")
            .MaximumLength(50).WithMessage("Member last name cannot exceed 50 characters.");
    }
}
