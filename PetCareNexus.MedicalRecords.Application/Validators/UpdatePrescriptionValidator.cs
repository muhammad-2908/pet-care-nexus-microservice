// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Validator for updating an existing prescription
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using FluentValidation;
using PetCareNexus.MedicalRecords.Application.DTOs;

namespace PetCareNexus.MedicalRecords.Application.Validators;

/// <summary>
/// Validates data when updating an existing prescription.
/// This ensures that all required fields are provided and formatted correctly.
/// Similar to create validation but for updates to existing records.
/// </summary>
public class UpdatePrescriptionValidator : AbstractValidator<UpdatePrescriptionDto>
{
    /// <summary>
    /// Sets up all validation rules for updating a prescription.
    /// </summary>
    public UpdatePrescriptionValidator()
    {
        // Dosage validation
        RuleFor(x => x.Dosage)
            .NotEmpty().WithMessage("Dosage is required.")
            .MaximumLength(100).WithMessage("Dosage cannot exceed 100 characters.");

        // Frequency validation
        RuleFor(x => x.Frequency)
            .NotEmpty().WithMessage("Frequency is required.")
            .MaximumLength(200).WithMessage("Frequency cannot exceed 200 characters.");

        // Duration validation
        RuleFor(x => x.Duration)
            .NotEmpty().WithMessage("Duration is required.")
            .MaximumLength(100).WithMessage("Duration cannot exceed 100 characters.");

        // Status validation
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required.")
            .MaximumLength(50).WithMessage("Status cannot exceed 50 characters.")
            .Must(x => new[] { "Active", "Completed", "Discontinued" }.Contains(x))
            .WithMessage("Status must be Active, Completed, or Discontinued.");

        // Instructions validation (optional but has max length if provided)
        RuleFor(x => x.Instructions)
            .MaximumLength(2000).WithMessage("Instructions cannot exceed 2000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Instructions));

        // RefillsAllowed validation (optional but must be valid if provided)
        RuleFor(x => x.RefillsAllowed)
            .GreaterThanOrEqualTo(0).WithMessage("Refills allowed cannot be negative.")
            .LessThanOrEqualTo(12).WithMessage("Refills allowed cannot exceed 12.")
            .When(x => x.RefillsAllowed.HasValue);
    }
}
