using FluentValidation;
using TaskManagement.Core.DTOs;

namespace TaskManagement.API.Validators;

public class CreateTaskItemValidator : AbstractValidator<CreateTaskItemDto>
{
    public CreateTaskItemValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title სავალდებულოა")
            .MaximumLength(200).WithMessage("Title მაქსიმუმ 200 სიმბოლო");

        RuleFor(x => x.ProjectId)
            .GreaterThan(0).WithMessage("ProjectId ვალიდური უნდა იყოს");

        RuleFor(x => x.AssignedUserId)
            .GreaterThan(0).WithMessage("AssignedUserId ვალიდური უნდა იყოს");
    }
}

public class UpdateTaskItemValidator : AbstractValidator<UpdateTaskItemDto>
{
    public UpdateTaskItemValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title სავალდებულოა")
            .MaximumLength(200).WithMessage("Title მაქსიმუმ 200 სიმბოლო");

        RuleFor(x => x.ProjectId)
            .GreaterThan(0).WithMessage("ProjectId ვალიდური უნდა იყოს");

        RuleFor(x => x.AssignedUserId)
            .GreaterThan(0).WithMessage("AssignedUserId ვალიდური უნდა იყოს");
    }
}