// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Validator for creating a new veterinarian schedule
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using FluentValidation;
using PetCareNexus.Appointment.Application.DTOs;

namespace PetCareNexus.Appointment.Application.Validators;

/// <summary>
/// Validates data when creating a new veterinarian schedule.
/// This ensures that all required fields are provided and formatted correctly.
/// Validation happens before the data reaches the database, catching errors early.
/// </summary>
public class CreateVeterinarianScheduleValidator : AbstractValidator<CreateVeterinarianScheduleDto>
{
    /// <summary>
    /// Sets up all validation rules for creating a veterinarian schedule.
    /// </summary>
    public CreateVeterinarianScheduleValidator()
    {
        // Veterinarian ID validation
        RuleFor(x => x.VeterinarianId)
            .NotEmpty().WithMessage("Veterinarian ID is required.");

        // Day of Week validation
        RuleFor(x => x.DayOfWeek)
            .InclusiveBetween(0, 6)
            .WithMessage("Day of week must be between 0 (Sunday) and 6 (Saturday).");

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
