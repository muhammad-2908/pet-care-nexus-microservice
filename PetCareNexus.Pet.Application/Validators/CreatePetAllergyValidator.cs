// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Validator for creating a new pet allergy
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using FluentValidation;
using PetCareNexus.Pet.Application.DTOs;

namespace PetCareNexus.Pet.Application.Validators;

public class CreatePetAllergyValidator : AbstractValidator<CreatePetAllergyDto>
{
    public CreatePetAllergyValidator()
    {
        RuleFor(x => x.PetId)
            .NotEmpty().WithMessage("Pet ID is required.");

        RuleFor(x => x.AllergyType)
            .NotEmpty().WithMessage("Allergy type is required.")
            .MaximumLength(50).WithMessage("Allergy type cannot exceed 50 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.");

        RuleFor(x => x.Severity)
            .MaximumLength(50).WithMessage("Severity cannot exceed 50 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Severity));
    }
}
