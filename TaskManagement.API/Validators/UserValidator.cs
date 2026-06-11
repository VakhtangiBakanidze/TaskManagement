using FluentValidation;
using TaskManagement.Core.DTOs;

namespace TaskManagement.API.Validators;

public class CreateUserValidator : AbstractValidator<CreateUserDto>
{
    public CreateUserValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("FirstName არ უნდა იყოს ცარიელი")
            .MaximumLength(50).WithMessage("FirstName მაქსიმუმ 50 სიმბოლო");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("LastName არ უნდა იყოს ცარიელი")
            .MaximumLength(50).WithMessage("LastName მაქსიმუმ 50 სიმბოლო");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email არ უნდა იყოს ცარიელი")
            .EmailAddress().WithMessage("Email ვალიდური ფორმატის უნდა იყოს");
    }
}

public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("FirstName არ უნდა იყოს ცარიელი")
            .MaximumLength(50).WithMessage("FirstName მაქსიმუმ 50 სიმბოლო");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("LastName არ უნდა იყოს ცარიელი")
            .MaximumLength(50).WithMessage("LastName მაქსიმუმ 50 სიმბოლო");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email არ უნდა იყოს ცარიელი")
            .EmailAddress().WithMessage("Email ვალიდური ფორმატის უნდა იყოს");
    }
}