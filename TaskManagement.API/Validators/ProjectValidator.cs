using FluentValidation;
using TaskManagement.Core.DTOs;

namespace TaskManagement.API.Validators;

public class CreateProjectValidator : AbstractValidator<CreateProjectDto>
{
    public CreateProjectValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name სავალდებულოა")
            .MaximumLength(100).WithMessage("Name მაქსიმუმ 100 სიმბოლო");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description მაქსიმუმ 500 სიმბოლო");
    }
}

public class UpdateProjectValidator : AbstractValidator<UpdateProjectDto>
{
    public UpdateProjectValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name სავალდებულოა")
            .MaximumLength(100).WithMessage("Name მაქსიმუმ 100 სიმბოლო");

        RuleFor(x => x.Description)
            .MaximumLength(500).WithMessage("Description მაქსიმუმ 500 სიმბოლო");
    }
}