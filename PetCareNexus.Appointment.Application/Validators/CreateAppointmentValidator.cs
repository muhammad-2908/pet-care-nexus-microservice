// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Validator for creating a new appointment
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using FluentValidation;
using PetCareNexus.Appointment.Application.DTOs;

namespace PetCareNexus.Appointment.Application.Validators;

/// <summary>
/// Validates data when creating a new appointment.
/// This ensures that all required fields are provided and formatted correctly.
/// Validation happens before the data reaches the database, catching errors early.
/// </summary>
public class CreateAppointmentValidator : AbstractValidator<CreateAppointmentDto>
{
    /// <summary>
    /// Sets up all validation rules for creating an appointment.
    /// </summary>
    public CreateAppointmentValidator()
    {
        // Pet ID validation
        RuleFor(x => x.PetId)
            .NotEmpty().WithMessage("Pet ID is required.");

        // Owner ID validation
        RuleFor(x => x.OwnerId)
            .NotEmpty().WithMessage("Owner ID is required.");

        // Veterinarian ID validation
        RuleFor(x => x.VeterinarianId)
            .NotEmpty().WithMessage("Veterinarian ID is required.");

        // Appointment Date validation
        RuleFor(x => x.AppointmentDate)
            .NotEmpty().WithMessage("Appointment date is required.")
            .Must(date => date.Date >= DateTime.Today)
            .WithMessage("Appointment date cannot be in the past.");

        // Start Time validation
        RuleFor(x => x.StartTime)
            .NotEmpty().WithMessage("Start time is required.");

        // End Time validation
        RuleFor(x => x.EndTime)
            .NotEmpty().WithMessage("End time is required.")
            .GreaterThan(x => x.StartTime)
            .WithMessage("End time must be after start time.");

        // Appointment Type validation
        RuleFor(x => x.AppointmentType)
            .NotEmpty().WithMessage("Appointment type is required.")
            .MaximumLength(50).WithMessage("Appointment type cannot exceed 50 characters.")
            .Must(x => new[] { "Checkup", "Surgery", "Emergency", "Vaccination", "FollowUp", "Other" }.Contains(x))
            .WithMessage("Appointment type must be one of: Checkup, Surgery, Emergency, Vaccination, FollowUp, Other.");

        // Reason validation (optional)
        RuleFor(x => x.Reason)
            .MaximumLength(500).WithMessage("Reason cannot exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Reason));

        // Notes validation (optional)
        RuleFor(x => x.Notes)
            .MaximumLength(2000).WithMessage("Notes cannot exceed 2000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}
