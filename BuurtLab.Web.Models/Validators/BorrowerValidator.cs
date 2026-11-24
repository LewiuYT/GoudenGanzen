using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using BuurtLab.Web.Models.Models;

namespace BuurtLab.Web.Data.Validators;

public class BorrowerValidator : AbstractValidator<BorrowerModel>
{
    public BorrowerValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("The borrower ID must be greater than 0.");

        RuleFor(x => x.LastName)
            .NotEmpty()
            .WithMessage("The last name is required.")
            .MaximumLength(50)
            .WithMessage("The last name cannot exceed 50 characters.");

        RuleFor(x => x.FirstName)
            .NotEmpty()
            .WithMessage("The first name is required.")
            .MaximumLength(50)
            .WithMessage("The first name cannot exceed 50 characters.");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .WithMessage("The phone number is required.");

        RuleFor(x => x.Email)
            .NotEmpty()
            .WithMessage("The email address is required.")
            .EmailAddress()
            .WithMessage("Please enter a valid email address.");

        RuleFor(x => x.Street)
            .NotEmpty()
            .WithMessage("The street is required.");

        RuleFor(x => x.City)
            .NotEmpty()
            .WithMessage("The city is required.");

        RuleFor(x => x.PostalCode)
            .NotEmpty()
            .WithMessage("The postal code is required.")
            .Matches(@"^\d{4}$")
            .WithMessage("A Belgian postal code must contain exactly 4 digits.");
    }
}