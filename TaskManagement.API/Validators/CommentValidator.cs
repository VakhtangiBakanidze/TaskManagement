using FluentValidation;
using TaskManagement.Core.DTOs;

namespace TaskManagement.API.Validators;

public class CreateCommentValidator : AbstractValidator<CreateCommentDto>
{
    public CreateCommentValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Content არ უნდა იყოს ცარიელი")
            .MaximumLength(1000).WithMessage("Content მაქსიმუმ 1000 სიმბოლო");

        RuleFor(x => x.TaskId)
            .GreaterThan(0).WithMessage("TaskId ვალიდური უნდა იყოს");
    }
}

public class UpdateCommentValidator : AbstractValidator<UpdateCommentDto>
{
    public UpdateCommentValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Content არ უნდა იყოს ცარიელი")
            .MaximumLength(1000).WithMessage("Content მაქსიმუმ 1000 სიმბოლო");
    }
}