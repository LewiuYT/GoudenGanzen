using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation;
using BuurtLab.Web.Data.Entities;

namespace BuurtLab.Web.Data.Validators;

public class BorrowingValidator : AbstractValidator<BorrowingEntity>
{
    public BorrowingValidator()
    {
        RuleFor(x => x.BorrowerId)
            .GreaterThan(0)
            .WithMessage("A borrower is required.");

        RuleFor(x => x.LoanDurationDays)
            .GreaterThan(0)
            .WithMessage("The loan duration must be at least 1 day.")
            .LessThanOrEqualTo(365)
            .WithMessage("The loan duration cannot exceed 365 days.");

        RuleFor(x => x.BorrowedAt)
            .NotEmpty()
            .WithMessage("The borrowing date is required.");

        RuleFor(x => x.DueDate)
            .GreaterThan(x => x.BorrowedAt)
            .WithMessage("The due date must be after the borrowing date.");

        RuleFor(x => x.ReturnedAt)
            .Must((borrowing, returnedAt) =>
                returnedAt == null || returnedAt >= borrowing.BorrowedAt)
            .WithMessage("The return date cannot be before the borrowing date.");

        RuleFor(x => x.Materials)
            .NotEmpty()
            .WithMessage("A borrowing must contain at least one material.");
    }
}