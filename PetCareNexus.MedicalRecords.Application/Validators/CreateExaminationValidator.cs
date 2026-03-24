// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Validator for creating a new examination
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using FluentValidation;
using PetCareNexus.MedicalRecords.Application.DTOs;

namespace PetCareNexus.MedicalRecords.Application.Validators;

/// <summary>
/// Validates data when creating a new examination.
/// This ensures that all required fields are provided and formatted correctly.
/// Validation happens before the data reaches the database, catching errors early.
/// </summary>
public class CreateExaminationValidator : AbstractValidator<CreateExaminationDto>
{
    /// <summary>
    /// Sets up all validation rules for creating an examination.
    /// </summary>
    public CreateExaminationValidator()
    {
        // PetId validation
        RuleFor(x => x.PetId)
            .NotEmpty().WithMessage("Pet ID is required.");

        // VeterinarianId validation
        RuleFor(x => x.VeterinarianId)
            .NotEmpty().WithMessage("Veterinarian ID is required.");

        // ExaminationDate validation
        RuleFor(x => x.ExaminationDate)
            .NotEmpty().WithMessage("Examination date is required.")
            .LessThanOrEqualTo(DateTime.UtcNow.AddDays(1))
            .WithMessage("Examination date cannot be in the future.");

        // ChiefComplaint validation (optional but has max length if provided)
        RuleFor(x => x.ChiefComplaint)
            .MaximumLength(500).WithMessage("Chief complaint cannot exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.ChiefComplaint));

        // Temperature validation (optional but must be valid if provided)
        RuleFor(x => x.Temperature)
            .GreaterThan(0).WithMessage("Temperature must be greater than 0.")
            .LessThan(120).WithMessage("Temperature must be less than 120°F (unrealistic value).")
            .When(x => x.Temperature.HasValue);

        // Weight validation (optional but must be valid if provided)
        RuleFor(x => x.Weight)
            .GreaterThan(0).WithMessage("Weight must be greater than 0.")
            .LessThan(1000).WithMessage("Weight must be less than 1000 lbs (unrealistic value).")
            .When(x => x.Weight.HasValue);

        // HeartRate validation (optional but must be valid if provided)
        RuleFor(x => x.HeartRate)
            .GreaterThan(0).WithMessage("Heart rate must be greater than 0.")
            .LessThan(500).WithMessage("Heart rate must be less than 500 bpm (unrealistic value).")
            .When(x => x.HeartRate.HasValue);

        // RespiratoryRate validation (optional but must be valid if provided)
        RuleFor(x => x.RespiratoryRate)
            .GreaterThan(0).WithMessage("Respiratory rate must be greater than 0.")
            .LessThan(200).WithMessage("Respiratory rate must be less than 200 breaths/min (unrealistic value).")
            .When(x => x.RespiratoryRate.HasValue);

        // ClinicalNotes validation (optional but has max length if provided)
        RuleFor(x => x.ClinicalNotes)
            .MaximumLength(5000).WithMessage("Clinical notes cannot exceed 5000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.ClinicalNotes));
    }
}
