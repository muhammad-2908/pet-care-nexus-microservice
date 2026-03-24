// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Validator for updating an existing veterinarian schedule
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using FluentValidation;
using PetCareNexus.Appointment.Application.DTOs;

namespace PetCareNexus.Appointment.Application.Validators;

/// <summary>
/// Validates data when updating an existing veterinarian schedule.
/// This ensures that all required fields are provided and formatted correctly.
/// </summary>
public class UpdateVeterinarianScheduleValidator : AbstractValidator<UpdateVeterinarianScheduleDto>
{
    /// <summary>
    /// Sets up all validation rules for updating a veterinarian schedule.
    /// </summary>
    public UpdateVeterinarianScheduleValidator()
    {
        // Start Time validation
        RuleFor(x => x.StartTime)
            .NotEmpty().WithMessage("Start time is required.");

        // End Time validation
        RuleFor(x => x.EndTime)
            .NotEmpty().WithMessage("End time is required.")
            .GreaterThan(x => x.StartTime)
            .WithMessage("End time must be after start time.");

        // Notes validation (optional)
        RuleFor(x => x.Notes)
            .MaximumLength(2000).WithMessage("Notes cannot exceed 2000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}
