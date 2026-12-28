using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation;
namespace HR_MS.Application.Features.Department.Commands.CreateDepartment
{
    public class CreateDepartmentValidator: AbstractValidator<CreateDepartmentCommand>
    {
        public CreateDepartmentValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Department name is required.")
                .MinimumLength(3).WithMessage("Department name must be at least 3 characters long.")
                .MaximumLength(50).WithMessage("Department name cannot be more than 50 characters.");
            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Department code is required.")
                .MinimumLength(3).WithMessage("Department code must be at least 3 characters long.")
                .MaximumLength(10).WithMessage("Department code cannot exceed 10 characters.")
                .Matches(@"^[a-zA-Z0-9]+$");
            RuleFor(x => x.Description)
                .MaximumLength(100).WithMessage("Description cannot exceed 100 characters.");
        }
    }
}
