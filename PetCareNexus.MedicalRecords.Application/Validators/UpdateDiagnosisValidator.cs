// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Validator for updating an existing diagnosis
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using FluentValidation;
using PetCareNexus.MedicalRecords.Application.DTOs;

namespace PetCareNexus.MedicalRecords.Application.Validators;

/// <summary>
/// Validates data when updating an existing diagnosis.
/// This ensures that all required fields are provided and formatted correctly.
/// Similar to create validation but for updates to existing records.
/// </summary>
public class UpdateDiagnosisValidator : AbstractValidator<UpdateDiagnosisDto>
{
    /// <summary>
    /// Sets up all validation rules for updating a diagnosis.
    /// </summary>
    public UpdateDiagnosisValidator()
    {
        // DiagnosisDescription validation
        RuleFor(x => x.DiagnosisDescription)
            .NotEmpty().WithMessage("Diagnosis description is required.")
            .MaximumLength(1000).WithMessage("Diagnosis description cannot exceed 1000 characters.");

        // DiagnosisCode validation (optional but has max length if provided)
        RuleFor(x => x.DiagnosisCode)
            .MaximumLength(50).WithMessage("Diagnosis code cannot exceed 50 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.DiagnosisCode));

        // Severity validation (optional but must be valid if provided)
        RuleFor(x => x.Severity)
            .MaximumLength(50).WithMessage("Severity cannot exceed 50 characters.")
            .Must(x => new[] { "Mild", "Moderate", "Severe", "Critical" }.Contains(x))
            .WithMessage("Severity must be Mild, Moderate, Severe, or Critical.")
            .When(x => !string.IsNullOrWhiteSpace(x.Severity));

        // Notes validation (optional but has max length if provided)
        RuleFor(x => x.Notes)
            .MaximumLength(2000).WithMessage("Notes cannot exceed 2000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}
