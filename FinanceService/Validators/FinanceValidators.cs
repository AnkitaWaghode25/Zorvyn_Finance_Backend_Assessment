using FinanceService.DTOs;
using FluentValidation;

namespace FinanceService.Validators;

public class CreateRecordDtoValidator : AbstractValidator<CreateRecordDto>
{
    private static readonly string[] ValidTypes = ["income", "expense"];

    public CreateRecordDtoValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be a positive value greater than zero.");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Transaction type is required.")
            .Must(t => ValidTypes.Contains(t))
            .WithMessage("Transaction type must be either 'income' or 'expense'.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required.")
            .MinimumLength(2).WithMessage("Category must be at least 2 characters long.")
            .MaximumLength(50).WithMessage("Category cannot exceed 50 characters.");

        RuleFor(x => x.Date)
            .NotEmpty().WithMessage("Transaction date is required.")
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Transaction date cannot be set in the future.");

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.")
            .When(x => x.Notes != null);
    }
}

public class UpdateRecordDtoValidator : AbstractValidator<UpdateRecordDto>
{
    private static readonly string[] ValidTypes = ["income", "expense"];

    public UpdateRecordDtoValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Amount must be a positive value greater than zero.")
            .When(x => x.Amount.HasValue);

        RuleFor(x => x.Type)
            .Must(t => ValidTypes.Contains(t!))
            .WithMessage("Transaction type must be either 'income' or 'expense'.")
            .When(x => x.Type != null);

        RuleFor(x => x.Category)
            .MinimumLength(2).WithMessage("Category must be at least 2 characters long.")
            .MaximumLength(50).WithMessage("Category cannot exceed 50 characters.")
            .When(x => x.Category != null);

        RuleFor(x => x.Date)
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("Transaction date cannot be set in the future.")
            .When(x => x.Date.HasValue);

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage("Notes cannot exceed 500 characters.")
            .When(x => x.Notes != null);
    }
}

public class FilterRecordDtoValidator : AbstractValidator<FilterRecordDto>
{
    public FilterRecordDtoValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("Page number must be greater than zero.");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("Page size must be between 1 and 100 records.");

        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .WithMessage("End date must be on or after the start date.")
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue);
    }
}
