using FluentValidation;
using UserService.DTOs;

namespace UserService.Validators;

public class CreateUserDtoValidator : AbstractValidator<CreateUserDto>
{
    private static readonly string[] ValidRoles = ["Viewer", "Analyst", "Admin"];

    public CreateUserDtoValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Full name is required.")
            .MinimumLength(2).WithMessage("Full name must be at least 2 characters long.")
            .MaximumLength(100).WithMessage("Full name cannot exceed 100 characters.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email address is required.")
            .EmailAddress().WithMessage("Please provide a valid email address.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
            .Matches("[A-Z]").WithMessage("Password must include at least one uppercase letter.")
            .Matches("[0-9]").WithMessage("Password must include at least one number.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must include at least one special character.");

        RuleFor(x => x.Role)
            .NotEmpty().WithMessage("Role is required.")
            .Must(r => ValidRoles.Contains(r))
            .WithMessage("Accepted roles are Viewer, Analyst, and Admin only.");
    }
}

public class UpdateUserDtoValidator : AbstractValidator<UpdateUserDto>
{
    public UpdateUserDtoValidator()
    {
        RuleFor(x => x.FullName)
            .MinimumLength(2).WithMessage("Full name must be at least 2 characters long.")
            .MaximumLength(100).WithMessage("Full name cannot exceed 100 characters.")
            .When(x => x.FullName != null);

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("Please provide a valid email address.")
            .When(x => x.Email != null);
    }
}

public class AssignRoleDtoValidator : AbstractValidator<AssignRoleDto>
{
    private static readonly string[] ValidRoles = ["Viewer", "Analyst", "Admin"];

    public AssignRoleDtoValidator()
    {
        RuleFor(x => x.Role)
            .NotEmpty().WithMessage("Role is required.")
            .Must(r => ValidRoles.Contains(r))
            .WithMessage("Accepted roles are Viewer, Analyst, and Admin only.");
    }
}
