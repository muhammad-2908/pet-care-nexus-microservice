// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Validator for creating a new prescription
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using FluentValidation;
using PetCareNexus.MedicalRecords.Application.DTOs;

namespace PetCareNexus.MedicalRecords.Application.Validators;

/// <summary>
/// Validates data when creating a new prescription.
/// This ensures that all required fields are provided and formatted correctly.
/// Validation happens before the data reaches the database, catching errors early.
/// </summary>
public class CreatePrescriptionValidator : AbstractValidator<CreatePrescriptionDto>
{
    /// <summary>
    /// Sets up all validation rules for creating a prescription.
    /// </summary>
    public CreatePrescriptionValidator()
    {
        // ExaminationId validation
        RuleFor(x => x.ExaminationId)
            .NotEmpty().WithMessage("Examination ID is required.");

        // MedicationName validation
        RuleFor(x => x.MedicationName)
            .NotEmpty().WithMessage("Medication name is required.")
            .MaximumLength(200).WithMessage("Medication name cannot exceed 200 characters.");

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

        // Instructions validation (optional but has max length if provided)
        RuleFor(x => x.Instructions)
            .MaximumLength(2000).WithMessage("Instructions cannot exceed 2000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Instructions));

        // PrescribedDate validation
        RuleFor(x => x.PrescribedDate)
            .NotEmpty().WithMessage("Prescribed date is required.")
            .LessThanOrEqualTo(DateTime.UtcNow.AddDays(1))
            .WithMessage("Prescribed date cannot be in the future.");

        // ExpirationDate validation (optional but must be after prescribed date if provided)
        RuleFor(x => x.ExpirationDate)
            .GreaterThan(x => x.PrescribedDate)
            .WithMessage("Expiration date must be after prescribed date.")
            .When(x => x.ExpirationDate.HasValue);

        // RefillsAllowed validation (optional but must be valid if provided)
        RuleFor(x => x.RefillsAllowed)
            .GreaterThanOrEqualTo(0).WithMessage("Refills allowed cannot be negative.")
            .LessThanOrEqualTo(12).WithMessage("Refills allowed cannot exceed 12.")
            .When(x => x.RefillsAllowed.HasValue);
    }
}
