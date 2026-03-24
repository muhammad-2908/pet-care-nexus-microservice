// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Validator for creating a new vaccination record
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using FluentValidation;
using PetCareNexus.Pet.Application.DTOs;

namespace PetCareNexus.Pet.Application.Validators;

public class CreateVaccinationValidator : AbstractValidator<CreateVaccinationDto>
{
    public CreateVaccinationValidator()
    {
        RuleFor(x => x.PetId)
            .NotEmpty().WithMessage("Pet ID is required.");

        RuleFor(x => x.VaccineName)
            .NotEmpty().WithMessage("Vaccine name is required.")
            .MaximumLength(100).WithMessage("Vaccine name cannot exceed 100 characters.");

        RuleFor(x => x.DateAdministered)
            .NotEmpty().WithMessage("Date administered is required.")
            .LessThanOrEqualTo(DateTime.Now).WithMessage("Date administered cannot be in the future.");

        RuleFor(x => x.NextDueDate)
            .GreaterThan(x => x.DateAdministered).WithMessage("Next due date must be after date administered.")
            .When(x => x.NextDueDate.HasValue);

        RuleFor(x => x.Notes)
            .MaximumLength(1000).WithMessage("Notes cannot exceed 1000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}
