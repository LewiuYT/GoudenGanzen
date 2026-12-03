using BuurtLab.Web.Models.Models;
using FluentValidation;

namespace BuurtLab.Web.Data.Validators;

public class BorrowingValidator : AbstractValidator<BorrowingCreateModel> {
    public BorrowingValidator() {
        RuleFor(x => x.BorrowerId)
            .GreaterThan(0)
            .WithMessage("A borrower is required.");

        RuleFor(x => x.MaterialId)
            .GreaterThan(0)
            .WithMessage("A material is required.");

        RuleFor(x => x.LoanDurationDays)
            .InclusiveBetween(1, 365)
            .WithMessage("The loan duration must be between 1 and 365 days.");

        RuleFor(x => x.BorrowedAt)
            .NotEmpty()
            .WithMessage("The borrowing date is required.")
            .Must(date => date <= DateTime.Now)
            .WithMessage("The borrowing date cannot be in the future.");

        RuleFor(x => x.ReturnedAt)
            .Must(date => date == null || date <= DateTime.Now)
            .WithMessage("The return date cannot be in the future.");

        RuleFor(x => x.ReturnedAt)
            .Must((borrowing, returnedAt) => returnedAt == null || returnedAt >= borrowing.BorrowedAt)
            .WithMessage("The return date cannot be before the borrowing date.");
    }
}