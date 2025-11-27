namespace TaskManager.Application.Validators;

using FluentValidation;
using TaskManager.API.DTOs;


public class CreateTaskDtoValidator : AbstractValidator<TaskCreateDto>
{
    public CreateTaskDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MinimumLength(3).WithMessage("Title must be at least 3 characters.");
    }
}
