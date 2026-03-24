// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Validator for creating a new pet owner
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using FluentValidation;
using PetCareNexus.PetOwner.Application.DTOs;

namespace PetCareNexus.PetOwner.Application.Validators;

/// <summary>
/// Validates data when creating a new pet owner.
/// This ensures that all required fields are provided and formatted correctly.
/// Validation happens before the data reaches the database, catching errors early.
/// </summary>
public class CreatePetOwnerValidator : AbstractValidator<CreatePetOwnerDto>
{
    /// <summary>
    /// Sets up all validation rules for creating a pet owner.
    /// </summary>
    public CreatePetOwnerValidator()
    {
        // First Name validation
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100).WithMessage("First name cannot exceed 100 characters.");

        // Last Name validation
        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100).WithMessage("Last name cannot exceed 100 characters.");

        // Email validation
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Invalid email format.")
            .MaximumLength(256).WithMessage("Email cannot exceed 256 characters.");

        // Phone Number validation
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required.")
            .Matches(@"^\(\d{3}\) \d{3}-\d{4}$")
            .WithMessage("Phone must be in format: (555) 123-4567");

        // Alternate Phone validation (optional but must match format if provided)
        RuleFor(x => x.AlternatePhone)
            .Matches(@"^\(\d{3}\) \d{3}-\d{4}$")
            .WithMessage("Alternate phone must be in format: (555) 123-4567")
            .When(x => !string.IsNullOrWhiteSpace(x.AlternatePhone));

        // Address validation (optional)
        RuleFor(x => x.Address)
            .MaximumLength(500).WithMessage("Address cannot exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Address));

        // City validation (optional)
        RuleFor(x => x.City)
            .MaximumLength(100).WithMessage("City cannot exceed 100 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.City));

        // State validation (optional)
        RuleFor(x => x.State)
            .MaximumLength(50).WithMessage("State cannot exceed 50 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.State));

        // ZIP Code validation (optional but must be valid format if provided)
        RuleFor(x => x.ZipCode)
            .Matches(@"^\d{5}(-\d{4})?$")
            .WithMessage("ZIP code must be in format: 12345 or 12345-6789")
            .When(x => !string.IsNullOrWhiteSpace(x.ZipCode));

        // Preferred Contact Method validation
        RuleFor(x => x.PreferredContactMethod)
            .NotEmpty().WithMessage("Preferred contact method is required.")
            .Must(x => new[] { "Email", "Phone", "SMS" }.Contains(x))
            .WithMessage("Preferred contact method must be Email, Phone, or SMS.");

        // Notes validation (optional)
        RuleFor(x => x.Notes)
            .MaximumLength(2000).WithMessage("Notes cannot exceed 2000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}
