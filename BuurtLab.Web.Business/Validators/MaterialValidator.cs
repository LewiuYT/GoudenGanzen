using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FluentValidation;
using BuurtLab.Web.Data.Entities;

namespace BuurtLab.Web.Data.Validators;

public class MaterialValidator : AbstractValidator<MaterialEntity>
{
    public MaterialValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("The name is required.")
            .MaximumLength(50)
            .WithMessage("The name cannot exceed 50 characters.");

        RuleFor(x => x.Description)
            .NotEmpty()
            .WithMessage("The description is required.")
            .MaximumLength(250)
            .WithMessage("The description cannot exceed 250 characters.");
    }
}