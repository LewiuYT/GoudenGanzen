using BuurtLab.Web.Models.Models;
using FluentValidation;

namespace BuurtLab.Web.Business.Validators;

public class BorrowingValidator : AbstractValidator<BorrowingModel>
{
    public BorrowingValidator()
    {
        RuleFor(x => x.BorrowerId)
            .NotEmpty().WithMessage("Borrower ID is required.");
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("ID is required.");
        RuleFor(x => x.BorrowedAt)
            .NotEmpty().WithMessage("Borrowed date is required.")
            .LessThanOrEqualTo(DateTime.Now).WithMessage("Borrowed date cannot be in the future.");
        RuleFor(x => x.DueDate)
            .NotEmpty().WithMessage("Due date is required.")
            .GreaterThan(x => x.BorrowedAt).WithMessage("Due date must be after borrowed date.");
    }
}
