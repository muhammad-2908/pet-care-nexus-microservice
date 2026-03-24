// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Validator for updating an existing treatment plan
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using FluentValidation;
using PetCareNexus.MedicalRecords.Application.DTOs;

namespace PetCareNexus.MedicalRecords.Application.Validators;

/// <summary>
/// Validates data when updating an existing treatment plan.
/// This ensures that all required fields are provided and formatted correctly.
/// Similar to create validation but for updates to existing records.
/// </summary>
public class UpdateTreatmentPlanValidator : AbstractValidator<UpdateTreatmentPlanDto>
{
    /// <summary>
    /// Sets up all validation rules for updating a treatment plan.
    /// </summary>
    public UpdateTreatmentPlanValidator()
    {
        // TreatmentDescription validation
        RuleFor(x => x.TreatmentDescription)
            .NotEmpty().WithMessage("Treatment description is required.")
            .MaximumLength(5000).WithMessage("Treatment description cannot exceed 5000 characters.");

        // Status validation
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required.")
            .MaximumLength(50).WithMessage("Status cannot exceed 50 characters.")
            .Must(x => new[] { "Active", "Completed", "Cancelled" }.Contains(x))
            .WithMessage("Status must be Active, Completed, or Cancelled.");

        // EndDate validation (optional but must be after start date if both provided)
        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate)
            .WithMessage("End date must be after start date.")
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue);

        // ProgressNotes validation (optional but has max length if provided)
        RuleFor(x => x.ProgressNotes)
            .MaximumLength(5000).WithMessage("Progress notes cannot exceed 5000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.ProgressNotes));

        // NextReviewDate validation (optional but should be in the future if provided)
        RuleFor(x => x.NextReviewDate)
            .GreaterThan(DateTime.UtcNow.AddDays(-1))
            .WithMessage("Next review date should not be in the past.")
            .When(x => x.NextReviewDate.HasValue);
    }
}
