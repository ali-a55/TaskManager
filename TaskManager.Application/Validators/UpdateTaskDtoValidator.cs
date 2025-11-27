namespace TaskManager.Application.Validators;

using FluentValidation;
using TaskManager.API.DTOs;

public class UpdateTaskDtoValidator : AbstractValidator<TaskUpdateDto>
{
    public UpdateTaskDtoValidator()
    {
        RuleFor(x => x.Title)
            .MinimumLength(3)
            .When(x => x.Title != null);
    }
}
