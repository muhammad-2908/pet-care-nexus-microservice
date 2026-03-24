// ============================================================================
// Author: Hemant Vijay
// Last Updated: Tuesday, 23-Dec-2025
// Description: Validator for updating an existing appointment
//
// This code is part of a practice project based on the '.NET Microservices for
// Azure Developers' course by Rodrigo Díaz Concha on LinkedIn Learning.
// ============================================================================

using FluentValidation;
using PetCareNexus.Appointment.Application.DTOs;

namespace PetCareNexus.Appointment.Application.Validators;

/// <summary>
/// Validates data when updating an existing appointment.
/// This ensures that all required fields are provided and formatted correctly.
/// </summary>
public class UpdateAppointmentValidator : AbstractValidator<UpdateAppointmentDto>
{
    /// <summary>
    /// Sets up all validation rules for updating an appointment.
    /// </summary>
    public UpdateAppointmentValidator()
    {
        // Appointment Date validation
        RuleFor(x => x.AppointmentDate)
            .NotEmpty().WithMessage("Appointment date is required.");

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

        // Status validation
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required.")
            .MaximumLength(50).WithMessage("Status cannot exceed 50 characters.")
            .Must(x => new[] { "Scheduled", "Confirmed", "InProgress", "Completed", "Cancelled", "NoShow" }.Contains(x))
            .WithMessage("Status must be one of: Scheduled, Confirmed, InProgress, Completed, Cancelled, NoShow.");

        // Reason validation (optional)
        RuleFor(x => x.Reason)
            .MaximumLength(500).WithMessage("Reason cannot exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Reason));

        // Notes validation (optional)
        RuleFor(x => x.Notes)
            .MaximumLength(2000).WithMessage("Notes cannot exceed 2000 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.Notes));

        // Cancellation Reason validation (optional, but required if status is Cancelled)
        RuleFor(x => x.CancellationReason)
            .NotEmpty().WithMessage("Cancellation reason is required when status is Cancelled.")
            .When(x => x.Status == "Cancelled");

        RuleFor(x => x.CancellationReason)
            .MaximumLength(500).WithMessage("Cancellation reason cannot exceed 500 characters.")
            .When(x => !string.IsNullOrWhiteSpace(x.CancellationReason));

        // Cancelled Date validation (required if status is Cancelled)
        RuleFor(x => x.CancelledDate)
            .NotNull().WithMessage("Cancelled date is required when status is Cancelled.")
            .When(x => x.Status == "Cancelled");

        // Confirmed Date validation (required if status is Confirmed)
        RuleFor(x => x.ConfirmedDate)
            .NotNull().WithMessage("Confirmed date is required when status is Confirmed.")
            .When(x => x.Status == "Confirmed");
    }
}
